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

    // Tocar un préstamo abre el mismo formulario, pero en modo edición
    private async void OnPrestamoTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject vista ||
            vista.BindingContext is not Prestamo prestamo)
            return;

        await Shell.Current.GoToAsync(
            "PrestamoForm",
            new ShellNavigationQueryParameters { { "Prestamo", prestamo } });
    }

    // Botón de eliminar de cada fila: pide confirmación antes de borrar
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.BindingContext is not Prestamo prestamo)
            return;

        string detalle = prestamo.YaDevuelto
            ? ""
            : " Las unidades prestadas volverán al inventario.";

        bool confirmar = await DisplayAlertAsync(
            "Eliminar préstamo",
            $"¿Seguro que deseas eliminar el préstamo de {prestamo.Objeto.Nombre} a {prestamo.Persona.Nombre}?{detalle}",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = InventarioService.EliminarPrestamo(prestamo);

        if (!resultado.Exito)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                resultado.Mensaje,
                "Aceptar");
        }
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