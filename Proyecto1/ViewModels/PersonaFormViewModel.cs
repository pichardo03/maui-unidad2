
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;
using System.Text.RegularExpressions;

namespace Proyecto1.ViewModels;

public partial class PersonaFormViewModel : ObservableObject, IQueryAttributable
{
    // MODO DEL FORMULARIO: crear (false) o editar una existente (true)

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Titulo))]
    [NotifyPropertyChangedFor(nameof(Subtitulo))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    private bool esEdicion;

    // Persona que se está editando (null cuando se crea una nueva)
    private Persona? personaEditando;

    public string Titulo => EsEdicion ? "Editar persona" : "Nueva persona";

    public string Subtitulo => EsEdicion
        ? "Modifica los datos de la persona"
        : "Los campos con * son obligatorios";

    public string TextoBotonGuardar => EsEdicion ? "Guardar cambios" : "Guardar persona";

    // Nombre guardado (no el que se esté escribiendo), para el mensaje de confirmar
    public string NombreRegistro => personaEditando?.Nombre ?? "";

    // Shell llama a este método cuando la lista navega aquí pasando una persona
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Persona", out var valor) && valor is Persona persona)
            CargarPersona(persona);
    }

    private void CargarPersona(Persona persona)
    {
        personaEditando = persona;

        Nombre = persona.Nombre;
        Telefono = persona.Telefono;
        Correo = persona.Correo;

        EsEdicion = true;
    }

    // Elimina la persona que se está editando (la página ya pidió confirmación)
    public ResultadoOperacion Eliminar()
    {
        if (personaEditando == null)
            return ResultadoOperacion.Error("No hay ninguna persona para eliminar.");

        return InventarioService.EliminarPersona(personaEditando);
    }

    // DATOS DEL FORMULARIO

    [ObservableProperty]
    private string nombre = "";

    [ObservableProperty]
    private string telefono = "";

    [ObservableProperty]
    private string correo = "";

    // MENSAJES DE ERROR

    [ObservableProperty]
    private string errorNombre = "";

    [ObservableProperty]
    private string errorTelefono = "";

    [ObservableProperty]
    private string errorCorreo = "";

    // EVENTO PARA NOTIFICAR QUE SE GUARDÓ CORRECTAMENTE
    public event EventHandler<string>? PersonaGuardada;

    // VALIDAR LOS CAMPOS
    private bool Validar()
    {
        ErrorNombre = "";
        ErrorTelefono = "";
        ErrorCorreo = "";

        bool esValido = true;

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            ErrorNombre = "El nombre es obligatorio.";
            esValido = false;
        }
        else if (Nombre.Trim().Length < 3)
        {
            ErrorNombre = "El nombre debe tener al menos 3 caracteres.";
            esValido = false;
        }

        if (string.IsNullOrWhiteSpace(Telefono))
        {
            ErrorTelefono = "El teléfono es obligatorio.";
            esValido = false;
        }
        else if (!Regex.IsMatch(
            Telefono.Trim(), @"^\+?[\d\s()-]{7,20}$"))
        {
            ErrorTelefono = "Introduce un teléfono válido.";
            esValido = false;
        }

        if (!string.IsNullOrWhiteSpace(Correo) &&
            !Regex.IsMatch(
                Correo.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ErrorCorreo = "Introduce un correo electrónico válido.";
            esValido = false;
        }

        return esValido;
    }

    // COMANDO DEL BOTÓN GUARDAR
    [RelayCommand]
    private void GuardarPersona()
    {
        if (!Validar())
            return;

        string nombreLimpio = Nombre.Trim();

        // MODO EDICIÓN: se actualiza la persona existente en vez de crear una nueva
        if (EsEdicion && personaEditando != null)
        {
            var edicion = InventarioService.ActualizarPersona(
                personaEditando,
                nombreLimpio,
                Telefono.Trim(),
                Correo.Trim());

            if (!edicion.Exito)
            {
                ErrorNombre = edicion.Mensaje;
                return;
            }

            PersonaGuardada?.Invoke(this, nombreLimpio);
            return;
        }

        // GUARDAR PERSONA
        DatosObjetos.Personas.Add(new Persona
        {
            Nombre = nombreLimpio,
            Telefono = Telefono.Trim(),
            Correo = Correo.Trim()
        });

        // LIMPIAR FORMULARIO
        Nombre = "";
        Telefono = "";
        Correo = "";

        ErrorNombre = "";
        ErrorTelefono = "";
        ErrorCorreo = "";

        // NOTIFICAR QUE EL REGISTRO FUE EXITOSO
        PersonaGuardada?.Invoke(this, nombreLimpio);
    }
}
