
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.ViewModels;

public partial class IntercambioFormViewModel : ObservableObject
{
    // LISTAS DISPONIBLES

    public IEnumerable<ObjetoItem> ObjetosDisponibles =>
        DatosObjetos.Objetos;

    public IEnumerable<Persona> PersonasDisponibles =>
        DatosObjetos.Personas;

    // CAMPOS DEL FORMULARIO

    [ObservableProperty]
    private ObjetoItem? objetoSeleccionado;

    [ObservableProperty]
    private string objetoRecibido = "";

    [ObservableProperty]
    private Persona? personaSeleccionada;

    [ObservableProperty]
    private DateTime fechaIntercambio = DateTime.Today;

    // ERRORES INLINE

    [ObservableProperty]
    private string errorObjeto = "";

    [ObservableProperty]
    private string errorObjetoRecibido = "";

    [ObservableProperty]
    private string errorPersona = "";

    [ObservableProperty]
    private string errorFecha = "";

    // AVISO INFORMATIVO

    [ObservableProperty]
    private string aviso = "";

    [ObservableProperty]
    private bool tieneAviso;

    // EVENTO DE GUARDADO EXITOSO

    public event EventHandler<string>? IntercambioGuardado;

    public IntercambioFormViewModel()
    {
        ActualizarDatos();
    }

    // ACTUALIZAR OBJETOS Y PERSONAS

    public void ActualizarDatos()
    {
        OnPropertyChanged(nameof(ObjetosDisponibles));
        OnPropertyChanged(nameof(PersonasDisponibles));

        if (DatosObjetos.Objetos.Count == 0 ||
            DatosObjetos.Personas.Count == 0)
        {
            Aviso =
                "Para crear un intercambio necesitas tener al menos un objeto y una persona registrados.";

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
        ErrorObjetoRecibido = "";
        ErrorPersona = "";
        ErrorFecha = "";

        bool esValido = true;

        // OBJETO QUE ENTREGAS

        if (ObjetoSeleccionado == null)
        {
            ErrorObjeto =
                "Debes seleccionar el objeto que vas a entregar.";

            esValido = false;
        }

        // OBJETO QUE RECIBES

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

        // PERSONA

        if (PersonaSeleccionada == null)
        {
            ErrorPersona =
                "Debes seleccionar la persona con quien intercambias.";

            esValido = false;
        }

        // FECHA

        if (FechaIntercambio.Date > DateTime.Today)
        {
            ErrorFecha =
                "La fecha del intercambio no puede ser futura.";

            esValido = false;
        }

        return esValido;
    }

    // COMANDO GUARDAR INTERCAMBIO

    [RelayCommand]
    private void GuardarIntercambio()
    {
        // MOSTRAR TODOS LOS ERRORES INLINE
        if (!Validar())
            return;

        var objeto = ObjetoSeleccionado!;
        var persona = PersonaSeleccionada!;
        string recibido = ObjetoRecibido.Trim();

        // GUARDAR INTERCAMBIO

        DatosObjetos.Intercambios.Add(new Intercambio
        {
            ObjetoOfrecido = objeto,
            ObjetoRecibido = recibido,
            Persona = persona,
            Fecha = FechaIntercambio
        });

        string mensaje =
            $"{objeto.Nombre} por {recibido}, con {persona.Nombre}.";

        // LIMPIAR FORMULARIO

        ObjetoSeleccionado = null;
        ObjetoRecibido = "";
        PersonaSeleccionada = null;
        FechaIntercambio = DateTime.Today;

        ErrorObjeto = "";
        ErrorObjetoRecibido = "";
        ErrorPersona = "";
        ErrorFecha = "";

        // NOTIFICAR GUARDADO EXITOSO

        IntercambioGuardado?.Invoke(this, mensaje);
    }
}
