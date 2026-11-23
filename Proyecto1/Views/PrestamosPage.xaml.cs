using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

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

    // La lógica de inventario vive en InventarioService.
    // Aquí solo se localiza el préstamo de la tarjeta y se llama al servicio.
    private async void OnDevolverClicked(object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.BindingContext is not Prestamo prestamo)
            return;

        // Evita un segundo toque mientras se procesa
        boton.IsEnabled = false;

        var resultado = InventarioService.Devolver(prestamo);

        if (!resultado.Exito)
        {
            boton.IsEnabled = true;
            await DisplayAlert("No se pudo devolver", resultado.Mensaje, "OK");
        }
    }
}