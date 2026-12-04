
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;
using SQLite;

namespace Proyecto1.ViewModels;

public partial class IntercambioFormViewModel :
    ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private Intercambio? intercambioEditando;

    // ==========================================
    // MODO DEL FORMULARIO
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Titulo))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    private bool esEdicion;

    public string Titulo =>
        EsEdicion
            ? "Editar intercambio"
            : "Nuevo intercambio";

    public string TextoBotonGuardar =>
        EsEdicion
            ? "Guardar cambios"
            : "Guardar intercambio";

    public string NombreRegistro =>
        intercambioEditando == null
            ? ""
            : $"{intercambioEditando.NombreOfrecido} por " +
              $"{intercambioEditando.ObjetoRecibido}";

    // ==========================================
    // CONTROL DE OPERACIONES
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarIntercambioCommand))]
    private bool estaGuardando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarIntercambioCommand))]
    private bool estaCargando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarIntercambioCommand))]
    private bool datosCargados;

    public bool PuedeGuardar =>
        !EstaGuardando &&
        !EstaCargando &&
        DatosCargados;

    // ==========================================
    // LISTAS DISPONIBLES DESDE SQLITE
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
    private string objetoRecibido = "";

    [ObservableProperty]
    private Persona? personaSeleccionada;

    [ObservableProperty]
    private DateTime fechaIntercambio = DateTime.Today;

    // ==========================================
    // ERRORES INLINE
    // ==========================================

    [ObservableProperty]
    private string errorObjeto = "";

    [ObservableProperty]
    private string errorObjetoRecibido = "";

    [ObservableProperty]
    private string errorPersona = "";

    [ObservableProperty]
    private string errorFecha = "";

    // ==========================================
    // AVISOS INFORMATIVOS
    // ==========================================

    [ObservableProperty]
    private string aviso = "";

    [ObservableProperty]
    private bool tieneAviso;

    // EVENTO DE GUARDADO EXITOSO

    public event EventHandler<string>? IntercambioGuardado;

    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    public IntercambioFormViewModel()
    {
    }

    // ==========================================
    // RECIBIR INTERCAMBIO PARA EDITAR
    // ==========================================

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Intercambio", out var valor) &&
            valor is Intercambio intercambio)
        {
            CargarIntercambio(intercambio);
        }
    }

    private void CargarIntercambio(
        Intercambio intercambio)
    {
        intercambioEditando = intercambio;

        EsEdicion = true;

        ObjetoSeleccionado =
            intercambio.ObjetoOfrecido;

        ObjetoRecibido =
            intercambio.ObjetoRecibido;

        PersonaSeleccionada =
            intercambio.Persona;

        FechaIntercambio =
            intercambio.Fecha;

        OnPropertyChanged(nameof(NombreRegistro));

        LimpiarErrores();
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
            // INICIALIZAR BASE DE DATOS

            await _database.InicializarAsync();

            // CONSERVAR LAS SELECCIONES

            Guid? objetoId =
                ObjetoSeleccionado?.Id ??
                intercambioEditando?.ObjetoOfrecidoId;

            Guid? personaId =
                PersonaSeleccionada?.Id ??
                intercambioEditando?.PersonaId;

            // OBTENER OBJETOS Y PERSONAS

            var objetos =
                await _database.ObtenerObjetosAsync();

            var personas =
                await _database.ObtenerPersonasAsync();

            // ORDENAR ALFABÉTICAMENTE

            ObjetosDisponibles = objetos
                .OrderBy(x => x.Nombre)
                .ToList();

            PersonasDisponibles = personas
                .OrderBy(x => x.Nombre)
                .ToList();

            // RECUPERAR SELECCIONES DE LOS PICKER

            ObjetoSeleccionado =
                ObjetosDisponibles.FirstOrDefault(
                    x => x.Id == objetoId);

            PersonaSeleccionada =
                PersonasDisponibles.FirstOrDefault(
                    x => x.Id == personaId);

            // COMPROBAR DATOS DISPONIBLES

            if (ObjetosDisponibles.Count == 0 ||
                PersonasDisponibles.Count == 0)
            {
                Aviso =
                    "Para crear un intercambio necesitas " +
                    "tener al menos un objeto y una persona registrados.";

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
    // LIMPIAR ERRORES AL MODIFICAR LOS CAMPOS
    // ==========================================

    partial void OnObjetoSeleccionadoChanged(
        ObjetoItem? value)
    {
        ErrorObjeto = "";
    }

    partial void OnObjetoRecibidoChanged(
        string value)
    {
        ErrorObjetoRecibido = "";
    }

    partial void OnPersonaSeleccionadaChanged(
        Persona? value)
    {
        ErrorPersona = "";
    }

    partial void OnFechaIntercambioChanged(
        DateTime value)
    {
        ErrorFecha = "";
    }

    // ==========================================
    // VALIDACIONES DEL FORMULARIO
    // ==========================================

    private bool Validar()
    {
        LimpiarErrores();

        bool esValido = true;

        // VALIDAR OBJETO QUE SE ENTREGA

        if (ObjetoSeleccionado == null)
        {
            ErrorObjeto =
                "Debes seleccionar el objeto que vas a entregar.";

            esValido = false;
        }

        // VALIDAR OBJETO QUE SE RECIBE

        if (string.IsNullOrWhiteSpace(ObjetoRecibido))
        {
            ErrorObjetoRecibido =
                "Debes escribir el objeto que vas a recibir.";

            esValido = false;
        }
        else if (ObjetoRecibido.Trim().Length < 3)
        {
            ErrorObjetoRecibido =
                "El nombre del objeto debe tener al menos 3 caracteres.";

            esValido = false;
        }

        // VALIDAR PERSONA

        if (PersonaSeleccionada == null)
        {
            ErrorPersona =
                "Debes seleccionar la persona con quien intercambias.";

            esValido = false;
        }

        // VALIDAR FECHA

        if (FechaIntercambio.Date > DateTime.Today)
        {
            ErrorFecha =
                "La fecha del intercambio no puede ser futura.";

            esValido = false;
        }

        return esValido;
    }

    // ==========================================
    // GUARDAR INTERCAMBIO EN SQLITE
    // ==========================================

    [RelayCommand(CanExecute = nameof(PuedeGuardar))]
    private async Task GuardarIntercambioAsync()
    {
        if (!PuedeGuardar || !Validar())
            return;

        EstaGuardando = true;

        string? mensaje = null;

        try
        {
            var objeto = ObjetoSeleccionado!;
            var persona = PersonaSeleccionada!;

            string recibido = ObjetoRecibido.Trim();

            bool editando = EsEdicion;

            // CREAR REGISTRO INDEPENDIENTE

            var intercambio = new Intercambio
            {
                Id = intercambioEditando?.Id ??
                     Guid.NewGuid(),

                ObjetoOfrecidoId = objeto.Id,
                PersonaId = persona.Id,

                ObjetoOfrecido = objeto,
                ObjetoRecibido = recibido,
                Persona = persona,

                Fecha = FechaIntercambio.Date
            };

            // GUARDAR O ACTUALIZAR EN SQLITE

            await _database.GuardarIntercambioAsync(
                intercambio);

            // PREPARAR MENSAJE DE CONFIRMACIÓN

            mensaje =
                $"{objeto.Nombre} por {recibido}, " +
                $"con {persona.Nombre}.";

            if (editando)
            {
                intercambioEditando = intercambio;

                OnPropertyChanged(nameof(NombreRegistro));
            }
            else
            {
                LimpiarFormulario();
            }
        }
        catch (InvalidOperationException ex)
        {
            ErrorObjetoRecibido = ex.Message;
        }
        catch (SQLiteException ex)
        {
            ErrorObjetoRecibido =
                "No se pudo guardar el intercambio en SQLite: " +
                ex.Message;
        }
        catch (Exception ex)
        {
            ErrorObjetoRecibido =
                "Ocurrió un error al guardar: " +
                ex.Message;
        }
        finally
        {
            EstaGuardando = false;
        }

        // NOTIFICAR GUARDADO EXITOSO

        if (mensaje != null)
        {
            IntercambioGuardado?.Invoke(
                this, mensaje);
        }
    }

    // ==========================================
    // ELIMINAR INTERCAMBIO DESDE SQLITE
    // ==========================================

    public async Task<ResultadoOperacion> EliminarAsync()
    {
        if (intercambioEditando == null)
        {
            return ResultadoOperacion.Error(
                "No hay ningún intercambio para eliminar.");
        }

        if (EstaGuardando || EstaCargando)
        {
            return ResultadoOperacion.Error(
                "Hay una operación en curso.");
        }

        EstaGuardando = true;

        try
        {
            await _database.EliminarIntercambioAsync(
                intercambioEditando.Id);

            return ResultadoOperacion.Ok(
                "Intercambio eliminado correctamente.");
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion.Error(
                ex.Message);
        }
        catch (Exception ex)
        {
            return ResultadoOperacion.Error(
                "No se pudo eliminar el intercambio: " +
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
        intercambioEditando = null;

        EsEdicion = false;

        ObjetoSeleccionado = null;
        ObjetoRecibido = "";
        PersonaSeleccionada = null;

        FechaIntercambio = DateTime.Today;

        OnPropertyChanged(nameof(NombreRegistro));

        LimpiarErrores();
    }

    // ==========================================
    // LIMPIAR ERRORES
    // ==========================================

    private void LimpiarErrores()
    {
        ErrorObjeto = "";
        ErrorObjetoRecibido = "";
        ErrorPersona = "";
        ErrorFecha = "";
    }
}
