using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;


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

    // Tocar un intercambio abre el mismo formulario, pero en modo edición
    private async void OnIntercambioTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject vista ||
            vista.BindingContext is not Intercambio intercambio)
            return;

        await Shell.Current.GoToAsync(
            "IntercambioForm",
            new ShellNavigationQueryParameters { { "Intercambio", intercambio } });
    }

    // Botón de eliminar de cada fila: pide confirmación antes de borrar
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.BindingContext is not Intercambio intercambio)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar intercambio",
            $"¿Seguro que deseas eliminar el intercambio de {intercambio.ObjetoOfrecido.Nombre} por {intercambio.ObjetoRecibido}? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = InventarioService.EliminarIntercambio(intercambio);

        if (!resultado.Exito)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                resultado.Mensaje,
                "Aceptar");
        }
    }
}
