using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class PrestamoFormPage : ContentPage
{
    public PrestamoFormPage()
    {
        InitializeComponent();

        ObjetoPicker.ItemDisplayBinding = new Binding("Nombre");
        PersonaPicker.ItemDisplayBinding = new Binding("Nombre");

        ObjetoPicker.ItemsSource = DatosObjetos.Objetos;
        PersonaPicker.ItemsSource = DatosObjetos.Personas;

        FechaPrestamoPicker.Date = DateTime.Today;
        FechaLimitePicker.Date = DateTime.Today.AddDays(7);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (DatosObjetos.Objetos.Count == 0 || DatosObjetos.Personas.Count == 0)
        {
            AvisoLabel.Text =
                "Para crear un préstamo necesitas tener al menos un objeto y una persona registrados.";
            AvisoLabel.IsVisible = true;
        }
        else
        {
            AvisoLabel.IsVisible = false;
        }
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        ObjetoItem? objeto = ObjetoPicker.SelectedItem as ObjetoItem;
        Persona? persona = PersonaPicker.SelectedItem as Persona;

        DateTime fechaPrestamo = (DateTime?)FechaPrestamoPicker.Date ?? DateTime.Today;
        DateTime fechaLimite = (DateTime?)FechaLimitePicker.Date ?? DateTime.Today;

        if (objeto == null)
        {
            MostrarError("Selecciona el objeto que vas a prestar.");
            return;
        }

        if (persona == null)
        {
            MostrarError("Selecciona la persona a quien le prestas el objeto.");
            return;
        }

        if (fechaLimite.Date < fechaPrestamo.Date)
        {
            MostrarError("La fecha límite no puede ser anterior a la fecha del préstamo.");
            return;
        }

        ErrorLabel.IsVisible = false;

        DatosObjetos.Prestamos.Add(new Prestamo
        {
            Objeto = objeto,
            Persona = persona,
            FechaPrestamo = fechaPrestamo,
            FechaLimite = fechaLimite,
            Estado = "Prestado"
        });

        await DisplayAlertAsync(
            "Préstamo creado",
            $"{objeto.Nombre} fue prestado a {persona.Nombre}.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
