using Proyecto1.Services;

namespace Proyecto1.Views;

// Listado de PRÉSTAMOS
public partial class PrestamosPage : ContentPage
{
    public PrestamosPage()
    {
        InitializeComponent();
        ListaPrestamos.ItemsSource = DatosObjetos.Prestamos;
    }

    private async void OnNuevoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("PrestamoForm");
    }
}
