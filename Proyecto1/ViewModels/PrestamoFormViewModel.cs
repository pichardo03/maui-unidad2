
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;
using SQLite;

namespace Proyecto1.ViewModels;

public partial class PrestamoFormViewModel :
    ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private Prestamo? prestamoEditando;

    // ==========================================
    // MODO DEL FORMULARIO
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Titulo))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    [NotifyPropertyChangedFor(nameof(PuedeEditarInventario))]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarPrestamoCommand))]
    private bool esEdicion;

    public string Titulo =>
        EsEdicion ? "Editar préstamo" : "Nuevo préstamo";

    public string TextoBotonGuardar =>
        EsEdicion ? "Guardar cambios" : "Guardar préstamo";

    public bool PuedeEditarInventario =>
        prestamoEditando?.YaDevuelto != true;

    public string NombreRegistro =>
        prestamoEditando == null
            ? ""
            : $"{prestamoEditando.NombreObjeto} a " +
              $"{prestamoEditando.NombrePersona}";

    [ObservableProperty]
    private string avisoEdicion = "";

    [ObservableProperty]
    private bool tieneAvisoEdicion;

    // ==========================================
    // CONTROL DE OPERACIONES
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarPrestamoCommand))]
    private bool estaGuardando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarPrestamoCommand))]
    private bool estaCargando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarPrestamoCommand))]
    private bool datosCargados;

    public bool PuedeGuardar =>
        !EstaGuardando &&
        !EstaCargando &&
        DatosCargados &&
        PuedeEditarInventario;

    // ==========================================
    // LISTAS DESDE SQLITE
    // ==========================================

    [ObservableProperty]
    private List<ObjetoItem> objetosDisponibles = new();

    [ObservableProperty]
    private List<Persona> personasDisponibles = new();

    // ==========================================
    // CAMPOS DEL FORMULARIO
    // ==========================================

    [ObservableProperty]
    private ObjetoItem? objetoSeleccionado;

    [ObservableProperty]
    private Persona? personaSeleccionada;

    [ObservableProperty]
    private string cantidadPrestar = "";

    [ObservableProperty]
    private DateTime fechaPrestamo = DateTime.Today;

    [ObservableProperty]
    private DateTime fechaLimite =
        DateTime.Today.AddDays(7);

    // ==========================================
    // INFORMACIÓN DEL INVENTARIO
    // ==========================================

    [ObservableProperty]
    private string infoInventario = "";

    [ObservableProperty]
    private bool tieneInfoInventario;

    // ==========================================
    // ERRORES INDIVIDUALES
    // ==========================================

    [ObservableProperty]
    private string errorObjeto = "";

    [ObservableProperty]
    private string errorPersona = "";

    [ObservableProperty]
    private string errorCantidad = "";

    [ObservableProperty]
    private string errorFechaPrestamo = "";

    [ObservableProperty]
    private string errorFechaLimite = "";

    // ==========================================
    // AVISOS
    // ==========================================

    [ObservableProperty]
    private string aviso = "";

    [ObservableProperty]
    private bool tieneAviso;

    public event EventHandler<string>? PrestamoGuardado;

    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    public PrestamoFormViewModel()
    {
    }

    // ==========================================
    // RECIBIR PRÉSTAMO PARA EDITAR
    // ==========================================

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Prestamo", out var valor) &&
            valor is Prestamo prestamo)
        {
            CargarPrestamo(prestamo);
        }
    }

    private void CargarPrestamo(Prestamo prestamo)
    {
        prestamoEditando = prestamo;

        EsEdicion = true;

        ObjetoSeleccionado = prestamo.Objeto;
        PersonaSeleccionada = prestamo.Persona;

        CantidadPrestar =
            prestamo.CantidadPrestada.ToString();

        FechaPrestamo = prestamo.FechaPrestamo;
        FechaLimite = prestamo.FechaLimite;

        AvisoEdicion = prestamo.YaDevuelto
            ? "Este préstamo ya fue devuelto y no puede modificarse."
            : "";

        TieneAvisoEdicion = prestamo.YaDevuelto;

        OnPropertyChanged(nameof(NombreRegistro));
        OnPropertyChanged(nameof(PuedeEditarInventario));
        OnPropertyChanged(nameof(PuedeGuardar));

        GuardarPrestamoCommand.NotifyCanExecuteChanged();

        LimpiarErrores();

        ActualizarInfoInventario();
    }

    // ==========================================
    // CARGAR OBJETOS Y PERSONAS DESDE SQLITE
    // ==========================================

    public async Task ActualizarDatosAsync()
    {
        if (EstaCargando || EstaGuardando)
            return;

        EstaCargando = true;
        DatosCargados = false;

        try
        {
            await _database.InicializarAsync();

            // Conservar las selecciones actuales

            Guid? objetoId =
                ObjetoSeleccionado?.Id ??
                prestamoEditando?.ObjetoId;

            Guid? personaId =
                PersonaSeleccionada?.Id ??
                prestamoEditando?.PersonaId;

            // Obtener información actualizada

            var objetos =
                await _database.ObtenerObjetosAsync();

            var personas =
                await _database.ObtenerPersonasAsync();

            ObjetosDisponibles = objetos
                .OrderBy(x => x.Nombre)
                .ToList();

            PersonasDisponibles = personas
                .OrderBy(x => x.Nombre)
                .ToList();

            // Recuperar las selecciones de los Picker

            ObjetoSeleccionado =
                ObjetosDisponibles.FirstOrDefault(
                    x => x.Id == objetoId);

            PersonaSeleccionada =
                PersonasDisponibles.FirstOrDefault(
                    x => x.Id == personaId);

            ActualizarInfoInventario();

            if (ObjetosDisponibles.Count == 0 ||
                PersonasDisponibles.Count == 0)
            {
                Aviso =
                    "Para crear un préstamo necesitas tener " +
                    "al menos un objeto y una persona registrados.";

                TieneAviso = true;
            }
            else
            {
                Aviso = "";
                TieneAviso = false;
            }

            DatosCargados = true;
        }
        catch (Exception ex)
        {
            Aviso =
                "No se pudieron cargar los datos: " +
                ex.Message;

            TieneAviso = true;
        }
        finally
        {
            EstaCargando = false;
        }
    }



    // ==========================================
    // UNIDADES RESERVADAS AL EDITAR
    // ==========================================

    private int UnidadesReservadas(ObjetoItem? objeto)
    {
        if (!EsEdicion ||
            prestamoEditando == null ||
            prestamoEditando.YaDevuelto ||
            objeto == null)
        {
            return 0;
        }

        return prestamoEditando.ObjetoId == objeto.Id
            ? prestamoEditando.CantidadPrestada
            : 0;
    }

    // ==========================================
    // CAMBIOS EN LOS CAMPOS
    // ==========================================

    partial void OnObjetoSeleccionadoChanged(
        ObjetoItem? value)
    {
        ErrorObjeto = "";
        ErrorCantidad = "";

        ActualizarInfoInventario();
    }

    partial void OnPersonaSeleccionadaChanged(
        Persona? value)
    {
        ErrorPersona = "";
    }

    partial void OnCantidadPrestarChanged(string value)
    {
        ErrorCantidad = "";
    }

    partial void OnFechaPrestamoChanged(DateTime value)
    {
        ErrorFechaPrestamo = "";
        ErrorFechaLimite = "";
    }

    partial void OnFechaLimiteChanged(DateTime value)
    {
        ErrorFechaLimite = "";
    }

    // ==========================================
    // MOSTRAR INVENTARIO DISPONIBLE
    // ==========================================

    private void ActualizarInfoInventario()
    {
        if (ObjetoSeleccionado == null)
        {
            InfoInventario = "";
            TieneInfoInventario = false;

            return;
        }

        int disponible =
            ObjetoSeleccionado.CantidadDisponible +
            UnidadesReservadas(ObjetoSeleccionado);

        InfoInventario = disponible <= 0
            ? "Sin existencias disponibles."
            : $"Disponibles: {disponible} de " +
              $"{ObjetoSeleccionado.CantidadTotal}";

        TieneInfoInventario = true;
    }

    // ==========================================
    // VALIDACIONES DEL FORMULARIO
    // ==========================================

    private bool Validar()
    {
        LimpiarErrores();

        bool esValido = true;

        if (!PuedeEditarInventario)
        {
            ErrorCantidad =
                "Un préstamo devuelto no puede modificarse.";

            return false;
        }

        // VALIDAR OBJETO

        if (ObjetoSeleccionado == null)
        {
            ErrorObjeto =
                "Debes seleccionar el objeto que vas a prestar.";

            esValido = false;
        }

        // VALIDAR PERSONA

        if (PersonaSeleccionada == null)
        {
            ErrorPersona =
                "Debes seleccionar la persona que recibirá el préstamo.";

            esValido = false;
        }

        // VALIDAR CANTIDAD

        if (string.IsNullOrWhiteSpace(CantidadPrestar))
        {
            ErrorCantidad =
                "Debes introducir la cantidad.";

            esValido = false;
        }
        else if (!int.TryParse(
                     CantidadPrestar.Trim(),
                     out int cantidad) ||
                 cantidad <= 0)
        {
            ErrorCantidad =
                "La cantidad debe ser un número entero mayor que cero.";

            esValido = false;
        }
        else if (ObjetoSeleccionado != null)
        {
            int disponible =
                ObjetoSeleccionado.CantidadDisponible +
                UnidadesReservadas(ObjetoSeleccionado);

            if (cantidad > disponible)
            {
                ErrorCantidad =
                    $"Solo tienes {disponible} unidades disponibles.";

                esValido = false;
            }
        }

        // VALIDAR FECHA DEL PRÉSTAMO

        if (FechaPrestamo.Date > DateTime.Today)
        {
            ErrorFechaPrestamo =
                "La fecha del préstamo no puede ser futura.";

            esValido = false;
        }

        // VALIDAR FECHA LÍMITE

        if (FechaLimite.Date < FechaPrestamo.Date)
        {
            ErrorFechaLimite =
                "La fecha límite no puede ser anterior al préstamo.";

            esValido = false;
        }

        return esValido;
    }

    // ==========================================
    // GUARDAR PRÉSTAMO EN SQLITE
    // ==========================================

    [RelayCommand(CanExecute = nameof(PuedeGuardar))]
    private async Task GuardarPrestamoAsync()
    {
        if (!PuedeGuardar || !Validar())
            return;

        EstaGuardando = true;

        string? mensaje = null;

        try
        {
            var objeto = ObjetoSeleccionado!;
            var persona = PersonaSeleccionada!;

            int cantidad =
                int.Parse(CantidadPrestar.Trim());

            bool editando = EsEdicion;

            // Crear un registro independiente

            var prestamo = new Prestamo
            {
                Id = prestamoEditando?.Id ??
                     Guid.NewGuid(),

                ObjetoId = objeto.Id,
                PersonaId = persona.Id,

                Objeto = objeto,
                Persona = persona,

                CantidadPrestada = cantidad,

                FechaPrestamo = FechaPrestamo.Date,
                FechaLimite = FechaLimite.Date,

                Estado = "Prestado",
                FechaDevolucion = null
            };

            // SQLite guarda el préstamo y modifica
            // el inventario dentro de una transacción.

            await _database.GuardarPrestamoAsync(
                prestamo);

            if (editando)
            {
                prestamoEditando = prestamo;

                mensaje =
                    $"El préstamo de {objeto.Nombre} " +
                    $"a {persona.Nombre} fue actualizado.";
            }
            else
            {
                mensaje = cantidad == 1
                    ? $"1 unidad de {objeto.Nombre} " +
                      $"fue prestada a {persona.Nombre}."

                    : $"{cantidad} unidades de {objeto.Nombre} " +
                      $"fueron prestadas a {persona.Nombre}.";

                LimpiarFormulario();
            }
        }
        catch (InvalidOperationException ex)
        {
            ErrorCantidad = ex.Message;
        }
        catch (SQLiteException ex)
        {
            ErrorCantidad =
                "No se pudo guardar el préstamo en SQLite: " +
                ex.Message;
        }
        catch (Exception ex)
        {
            ErrorCantidad =
                "Ocurrió un error al guardar: " +
                ex.Message;
        }
        finally
        {
            EstaGuardando = false;
        }

        if (mensaje != null)
        {
            PrestamoGuardado?.Invoke(this, mensaje);
        }
        else
        {
            // Actualizar existencias si la operación falló.

            string errorAnterior = ErrorCantidad;

            await ActualizarDatosAsync();

            ErrorCantidad = errorAnterior;
        }
    }

    // ==========================================
    // ELIMINAR PRÉSTAMO DE SQLITE
    // ==========================================

    public async Task<ResultadoOperacion> EliminarAsync()
    {
        if (prestamoEditando == null)
        {
            return ResultadoOperacion.Error(
                "No hay ningún préstamo para eliminar.");
        }

        if (EstaGuardando || EstaCargando)
        {
            return ResultadoOperacion.Error(
                "Hay una operación en curso.");
        }

        EstaGuardando = true;

        try
        {
            // SQLite recupera las unidades si el
            // préstamo todavía no ha sido devuelto.

            await _database.EliminarPrestamoAsync(
                prestamoEditando.Id);

            return ResultadoOperacion.Ok(
                "Préstamo eliminado correctamente.");
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion.Error(
                ex.Message);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Error(
                "No se pudo eliminar el préstamo: " +
                ex.Message);
        }
        finally
        {
            EstaGuardando = false;
        }
    }
  

    // ==========================================
    // LIMPIAR FORMULARIO
    // ==========================================

    public void LimpiarFormulario()
    {
        prestamoEditando = null;

        EsEdicion = false;

        ObjetoSeleccionado = null;
        PersonaSeleccionada = null;

        CantidadPrestar = "";

        FechaPrestamo = DateTime.Today;
        FechaLimite = DateTime.Today.AddDays(7);

        AvisoEdicion = "";
        TieneAvisoEdicion = false;

        InfoInventario = "";
        TieneInfoInventario = false;

        OnPropertyChanged(nameof(NombreRegistro));
        OnPropertyChanged(nameof(PuedeEditarInventario));
        OnPropertyChanged(nameof(PuedeGuardar));

        GuardarPrestamoCommand.NotifyCanExecuteChanged();

        LimpiarErrores();
    }

    // ==========================================
    // LIMPIAR ERRORES
    // ==========================================

    private void LimpiarErrores()
    {
        ErrorObjeto = "";
        ErrorPersona = "";
        ErrorCantidad = "";
        ErrorFechaPrestamo = "";
        ErrorFechaLimite = "";
    }
}
