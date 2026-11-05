using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class IntercambioFormPage : ContentPage
{
    public IntercambioFormPage()
    {
        InitializeComponent();

        ObjetoPicker.ItemDisplayBinding = new Binding("Nombre");
        PersonaPicker.ItemDisplayBinding = new Binding("Nombre");

        ObjetoPicker.ItemsSource = DatosObjetos.Objetos;
        PersonaPicker.ItemsSource = DatosObjetos.Personas;

        FechaPicker.Date = DateTime.Today;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (DatosObjetos.Objetos.Count == 0 || DatosObjetos.Personas.Count == 0)
        {
            AvisoLabel.Text =
                "Para crear un intercambio necesitas tener al menos un objeto y una persona registrados.";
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
        string recibido = RecibidoEntry.Text?.Trim() ?? "";
        DateTime fecha = (DateTime?)FechaPicker.Date ?? DateTime.Today;

        if (objeto == null)
        {
            MostrarError("Selecciona el objeto que vas a entregar.");
            return;
        }

        if (recibido.Length == 0)
        {
            MostrarError("Escribe el objeto que vas a recibir.");
            return;
        }

        if (persona == null)
        {
            MostrarError("Selecciona la persona con quien intercambias.");
            return;
        }

        ErrorLabel.IsVisible = false;

        DatosObjetos.Intercambios.Add(new Intercambio
        {
            ObjetoOfrecido = objeto,
            ObjetoRecibido = recibido,
            Persona = persona,
            Fecha = fecha
        });

        await DisplayAlertAsync(
            "Intercambio creado",
            $"{objeto.Nombre} por {recibido}, con {persona.Nombre}.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
