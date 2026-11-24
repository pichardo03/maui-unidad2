using Proyecto1.Models;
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

    // Tocar un objeto abre el mismo formulario, pero en modo edición
    private async void OnObjetoTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject vista ||
            vista.BindingContext is not ObjetoItem objeto)
            return;

        await Shell.Current.GoToAsync(
            "Formulario",
            new ShellNavigationQueryParameters { { "Objeto", objeto } });
    }

    // Botón de eliminar de cada fila: pide confirmación antes de borrar
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.BindingContext is not ObjetoItem objeto)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar objeto",
            $"¿Seguro que deseas eliminar \"{objeto.Nombre}\"? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = InventarioService.EliminarObjeto(objeto);

        if (!resultado.Exito)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                resultado.Mensaje,
                "Aceptar");
        }
    }
}
