using Proyecto1.Services;

namespace Proyecto1.Views;

// Listado de INTERCAMBIOS
public partial class IntercambiosPage : ContentPage
{
    public IntercambiosPage()
    {
        InitializeComponent();
        ListaIntercambios.ItemsSource = DatosObjetos.Intercambios;
    }

    private async void OnNuevoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("IntercambioForm");
    }
}
