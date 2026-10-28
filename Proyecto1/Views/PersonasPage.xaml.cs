using Proyecto1.Services;

namespace Proyecto1.Views;

// Listado de PERSONAS registradas
public partial class PersonasPage : ContentPage
{
    public PersonasPage()
    {
        InitializeComponent();
        ListaPersonas.ItemsSource = DatosObjetos.Personas;
    }

    private async void OnNuevaClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("PersonaForm");
    }
}
