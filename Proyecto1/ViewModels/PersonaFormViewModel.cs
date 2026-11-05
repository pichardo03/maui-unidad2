
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;
using System.Text.RegularExpressions;

namespace Proyecto1.ViewModels;

public partial class PersonaFormViewModel : ObservableObject
{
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
