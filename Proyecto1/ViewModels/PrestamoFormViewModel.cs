using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.ViewModels;

public partial class PrestamoFormViewModel : ObservableObject, IQueryAttributable
{
    // MODO DEL FORMULARIO: crear (false) o editar uno existente (true)

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Titulo))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    [NotifyPropertyChangedFor(nameof(PuedeEditarInventario))]
    private bool esEdicion;

    // Préstamo que se está editando (null cuando se crea uno nuevo)
    private Prestamo? prestamoEditando;

    public string Titulo => EsEdicion ? "Editar préstamo" : "Nuevo préstamo";

    public string TextoBotonGuardar => EsEdicion ? "Guardar cambios" : "Guardar préstamo";

    // Un préstamo ya devuelto no puede cambiar de objeto ni de cantidad
    // (el inventario ya se repuso); solo la persona y las fechas.
    public bool PuedeEditarInventario =>
        !(EsEdicion && prestamoEditando != null && prestamoEditando.YaDevuelto);

    [ObservableProperty]
    private string avisoEdicion = "";

    [ObservableProperty]
    private bool tieneAvisoEdicion;

    // Resumen del préstamo guardado, para el mensaje de confirmar
    public string NombreRegistro => prestamoEditando == null
        ? ""
        : $"{prestamoEditando.Objeto.Nombre} a {prestamoEditando.Persona.Nombre}";

    // Shell llama a este método cuando la lista navega aquí pasando un préstamo
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Prestamo", out var valor) && valor is Prestamo prestamo)
            CargarPrestamo(prestamo);
    }

    private void CargarPrestamo(Prestamo prestamo)
    {
        // Primero el préstamo y el modo: los cálculos de inventario los necesitan
        prestamoEditando = prestamo;
        EsEdicion = true;

        ObjetoSeleccionado = prestamo.Objeto;
        PersonaSeleccionada = prestamo.Persona;
        CantidadPrestar = prestamo.CantidadPrestada.ToString();
        FechaPrestamo = prestamo.FechaPrestamo;
        FechaLimite = prestamo.FechaLimite;

        if (prestamo.YaDevuelto)
        {
            AvisoEdicion =
                "Este préstamo ya fue devuelto: solo puedes cambiar la persona y las fechas.";
            TieneAvisoEdicion = true;
        }
    }

    // Unidades que este mismo préstamo ya tiene apartadas del objeto elegido
    // (se pueden reutilizar al editar). Al crear uno nuevo es 0.
    private int UnidadesReservadas(ObjetoItem? objeto)
    {
        if (!EsEdicion || prestamoEditando == null || prestamoEditando.YaDevuelto || objeto == null)
            return 0;

        return prestamoEditando.Objeto.Id == objeto.Id
            ? prestamoEditando.CantidadPrestada
            : 0;
    }

    // Elimina el préstamo que se está editando (la página ya pidió confirmación)
    public ResultadoOperacion Eliminar()
    {
        if (prestamoEditando == null)
            return ResultadoOperacion.Error("No hay ningún préstamo para eliminar.");

        return InventarioService.EliminarPrestamo(prestamoEditando);
    }

    // LISTAS DEL FORMULARIO

    public IEnumerable<ObjetoItem> ObjetosDisponibles =>
        DatosObjetos.Objetos;

    public IEnumerable<Persona> PersonasDisponibles =>
        DatosObjetos.Personas;

    // CAMPOS SELECCIONADOS

    [ObservableProperty]
    private ObjetoItem? objetoSeleccionado;

    [ObservableProperty]
    private Persona? personaSeleccionada;

    // Se usa texto (no int) para detectar vacío, decimales y letras
    [ObservableProperty]
    private string cantidadPrestar = "";

    [ObservableProperty]
    private DateTime fechaPrestamo = DateTime.Today;

    [ObservableProperty]
    private DateTime fechaLimite = DateTime.Today.AddDays(7);

    // INFORMACIÓN DE INVENTARIO DEL OBJETO ELEGIDO

    [ObservableProperty]
    private string infoInventario = "";

    [ObservableProperty]
    private bool tieneInfoInventario;

    // ERRORES INDIVIDUALES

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

    // AVISO INFORMATIVO

    [ObservableProperty]
    private string aviso = "";

    [ObservableProperty]
    private bool tieneAviso;

    // EVENTO PARA INFORMAR A LA PÁGINA
    public event EventHandler<string>? PrestamoGuardado;

    public PrestamoFormViewModel()
    {
        ActualizarDatos();
    }

    // Al cambiar de objeto, se actualiza la información de existencias
    partial void OnObjetoSeleccionadoChanged(ObjetoItem? value)
    {
        ErrorObjeto = "";
        ErrorCantidad = "";
        ActualizarInfoInventario();
    }

    // Al escribir la cantidad, se quita el error anterior
    partial void OnCantidadPrestarChanged(string value)
    {
        if (!string.IsNullOrEmpty(ErrorCantidad))
            ErrorCantidad = "";
    }

    private void ActualizarInfoInventario()
    {
        if (ObjetoSeleccionado == null)
        {
            InfoInventario = "";
            TieneInfoInventario = false;
            return;
        }

        int disponible =
            ObjetoSeleccionado.CantidadDisponible + UnidadesReservadas(ObjetoSeleccionado);

        InfoInventario = disponible <= 0
            ? "Sin existencias disponibles."
            : $"Disponibles: {disponible} de {ObjetoSeleccionado.CantidadTotal}";

        TieneInfoInventario = true;
    }

    // ACTUALIZAR LAS LISTAS Y EL AVISO

    public void ActualizarDatos()
    {
        // En modo edición no se vuelven a notificar las listas: así los Picker
        // conservan los datos cargados del registro.
        if (!EsEdicion)
        {
            OnPropertyChanged(nameof(ObjetosDisponibles));
            OnPropertyChanged(nameof(PersonasDisponibles));
        }

        ActualizarInfoInventario();

        if (DatosObjetos.Objetos.Count == 0 ||
            DatosObjetos.Personas.Count == 0)
        {
            Aviso =
                "Para crear un préstamo necesitas tener al menos un objeto y una persona registrados.";

            TieneAviso = true;
        }
        else
        {
            Aviso = "";
            TieneAviso = false;
        }
    }

    // VALIDAR TODOS LOS CAMPOS

    private bool Validar()
    {
        ErrorObjeto = "";
        ErrorPersona = "";
        ErrorCantidad = "";
        ErrorFechaPrestamo = "";
        ErrorFechaLimite = "";

        bool esValido = true;

        // Un préstamo ya devuelto no cambia de objeto ni de cantidad
        if (PuedeEditarInventario)
        {
            // VALIDACIÓN DEL OBJETO

            if (ObjetoSeleccionado == null)
            {
                ErrorObjeto =
                    "Debes seleccionar el objeto que vas a prestar.";

                esValido = false;
            }

            // VALIDACIÓN DE LA CANTIDAD (contra las existencias, en el servicio)

            if (ObjetoSeleccionado != null)
            {
                string? errorCant =
                    InventarioService.ValidarCantidadPrestamo(
                        ObjetoSeleccionado,
                        CantidadPrestar,
                        UnidadesReservadas(ObjetoSeleccionado));

                if (errorCant != null)
                {
                    ErrorCantidad = errorCant;
                    esValido = false;
                }
            }
        }

        // VALIDACIÓN DE LA PERSONA

        if (PersonaSeleccionada == null)
        {
            ErrorPersona =
                "Debes seleccionar la persona que recibirá el préstamo.";

            esValido = false;
        }

        // VALIDACIÓN DE FECHA DEL PRÉSTAMO

        if (FechaPrestamo.Date > DateTime.Today)
        {
            ErrorFechaPrestamo =
                "La fecha del préstamo no puede ser futura.";

            esValido = false;
        }

        // VALIDACIÓN DE FECHA LÍMITE

        if (FechaLimite.Date < FechaPrestamo.Date)
        {
            ErrorFechaLimite =
                "La fecha límite no puede ser anterior al préstamo.";

            esValido = false;
        }

        return esValido;
    }

    // COMANDO GUARDAR

    [RelayCommand]
    private void GuardarPrestamo()
    {
        if (!Validar())
            return;

        // MODO EDICIÓN: se actualiza el préstamo existente en vez de crear uno nuevo
        if (EsEdicion && prestamoEditando != null)
        {
            int cantidadEditada = PuedeEditarInventario
                ? int.Parse(CantidadPrestar.Trim())
                : prestamoEditando.CantidadPrestada;

            var edicion = InventarioService.ActualizarPrestamo(
                prestamoEditando,
                ObjetoSeleccionado,
                cantidadEditada,
                PersonaSeleccionada!,
                FechaPrestamo,
                FechaLimite);

            if (!edicion.Exito)
            {
                ErrorCantidad = edicion.Mensaje;
                ActualizarInfoInventario();
                return;
            }

            PrestamoGuardado?.Invoke(this,
                $"El préstamo de {NombreRegistro} fue actualizado.");
            return;
        }

        var objeto = ObjetoSeleccionado!;
        var persona = PersonaSeleccionada!;
        int cantidad = int.Parse(CantidadPrestar.Trim());

        var prestamo = new Prestamo
        {
            Objeto = objeto,
            Persona = persona,
            CantidadPrestada = cantidad,
            FechaPrestamo = FechaPrestamo,
            FechaLimite = FechaLimite,
            Estado = "Prestado"
        };

        // El servicio guarda el préstamo y descuenta el inventario.
        // Si falla, no se descuenta nada.
        var resultado = InventarioService.Prestar(prestamo);

        if (!resultado.Exito)
        {
            ErrorCantidad = resultado.Mensaje;
            ActualizarInfoInventario();
            return;
        }

        string mensaje = cantidad == 1
            ? $"1 unidad de {objeto.Nombre} fue prestada a {persona.Nombre}."
            : $"{cantidad} unidades de {objeto.Nombre} fueron prestadas a {persona.Nombre}.";

        // LIMPIAR FORMULARIO

        ObjetoSeleccionado = null;
        PersonaSeleccionada = null;
        CantidadPrestar = "";

        FechaPrestamo = DateTime.Today;
        FechaLimite = DateTime.Today.AddDays(7);

        ErrorObjeto = "";
        ErrorPersona = "";
        ErrorCantidad = "";
        ErrorFechaPrestamo = "";
        ErrorFechaLimite = "";

        // NOTIFICAR A LA PÁGINA

        PrestamoGuardado?.Invoke(this, mensaje);
    }
}