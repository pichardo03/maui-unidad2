using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class ListaPage : ContentPage
{
    public ListaPage()
    {
        InitializeComponent();
        ListaObjetos.ItemsSource = DatosObjetos.Objetos;
    }

    private async void OnNuevoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Formulario");
    }
}
