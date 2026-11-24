using Proyecto1.Models;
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

    // Tocar una persona abre el mismo formulario, pero en modo edición
    private async void OnPersonaTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject vista ||
            vista.BindingContext is not Persona persona)
            return;

        await Shell.Current.GoToAsync(
            "PersonaForm",
            new ShellNavigationQueryParameters { { "Persona", persona } });
    }

    // Botón de eliminar de cada fila: pide confirmación antes de borrar
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.BindingContext is not Persona persona)
            return;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar persona",
            $"¿Seguro que deseas eliminar a \"{persona.Nombre}\"? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = InventarioService.EliminarPersona(persona);

        if (!resultado.Exito)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                resultado.Mensaje,
                "Aceptar");
        }
    }
}
