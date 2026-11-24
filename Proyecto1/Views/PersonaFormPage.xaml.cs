
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class PersonaFormPage : ContentPage
{
    private readonly PersonaFormViewModel viewModel;

    public PersonaFormPage()
    {
        InitializeComponent();

        // CREAR Y CONECTAR EL VIEWMODEL
        viewModel = new PersonaFormViewModel();
        BindingContext = viewModel;

        // ESCUCHAR CUANDO SE GUARDA UNA PERSONA
        viewModel.PersonaGuardada += OnPersonaGuardada;
    }

    // MOSTRAR CONFIRMACIÓN Y REGRESAR AL LISTADO
    private async void OnPersonaGuardada(
        object? sender, string nombre)
    {
        await DisplayAlertAsync(
            viewModel.EsEdicion ? "Persona actualizada" : "Persona agregada",
            viewModel.EsEdicion
                ? $"{nombre} fue actualizada correctamente."
                : $"{nombre} fue guardada correctamente.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    // ELIMINAR: primero se pide confirmación, luego se borra y se regresa al listado
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Eliminar persona",
            $"¿Seguro que deseas eliminar a \"{viewModel.NombreRegistro}\"? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = viewModel.Eliminar();

        if (!resultado.Exito)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                resultado.Mensaje,
                "Aceptar");

            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        viewModel.PersonaGuardada -= OnPersonaGuardada;
    }
}
