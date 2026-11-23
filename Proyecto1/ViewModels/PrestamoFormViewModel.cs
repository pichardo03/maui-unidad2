using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.ViewModels;

public partial class PrestamoFormViewModel : ObservableObject
{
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

        InfoInventario = ObjetoSeleccionado.CantidadDisponible <= 0
            ? "Sin existencias disponibles."
            : $"Disponibles: {ObjetoSeleccionado.CantidadDisponible} de {ObjetoSeleccionado.CantidadTotal}";

        TieneInfoInventario = true;
    }

    // ACTUALIZAR LAS LISTAS Y EL AVISO

    public void ActualizarDatos()
    {
        OnPropertyChanged(nameof(ObjetosDisponibles));
        OnPropertyChanged(nameof(PersonasDisponibles));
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
                    ObjetoSeleccionado, CantidadPrestar);

            if (errorCant != null)
            {
                ErrorCantidad = errorCant;
                esValido = false;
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