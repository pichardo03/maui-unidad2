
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
            "Persona agregada",
            $"{nombre} fue guardada correctamente.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        viewModel.PersonaGuardada -= OnPersonaGuardada;
    }
}
