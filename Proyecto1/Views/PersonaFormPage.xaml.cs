using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class PersonaFormPage : ContentPage
{
    public PersonaFormPage()
    {
        InitializeComponent();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        string nombre = NombreEntry.Text?.Trim() ?? "";
        string telefono = TelefonoEntry.Text?.Trim() ?? "";
        string correo = CorreoEntry.Text?.Trim() ?? "";

        if (nombre.Length == 0)
        {
            MostrarError("Escribe el nombre de la persona.");
            return;
        }

        if (telefono.Length == 0)
        {
            MostrarError("Escribe el teléfono de la persona.");
            return;
        }

        if (correo.Length > 0 && !correo.Contains('@'))
        {
            MostrarError("El correo no es válido.");
            return;
        }

        ErrorLabel.IsVisible = false;

        DatosObjetos.Personas.Add(new Persona
        {
            Nombre = nombre,
            Telefono = telefono,
            Correo = correo
        });

        await DisplayAlertAsync(
            "Persona agregada",
            $"{nombre} fue guardada correctamente.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
