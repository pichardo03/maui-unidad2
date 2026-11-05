
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class IntercambioFormPage : ContentPage
{
    private readonly IntercambioFormViewModel viewModel;

    public IntercambioFormPage()
    {
        InitializeComponent();

        // CREAR Y CONECTAR VIEWMODEL
        viewModel = new IntercambioFormViewModel();

        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // ACTUALIZAR LISTAS Y AVISOS
        viewModel.ActualizarDatos();

        // ESCUCHAR GUARDADO EXITOSO
        viewModel.IntercambioGuardado -= OnIntercambioGuardado;
        viewModel.IntercambioGuardado += OnIntercambioGuardado;
    }

    private async void OnIntercambioGuardado(
        object? sender, string mensaje)
    {
        // MOSTRAR ALERTA DE ÉXITO
        await DisplayAlertAsync(
            "Intercambio creado",
            mensaje,
            "Aceptar");

        // REGRESAR AL LISTADO
        await Shell.Current.GoToAsync("..");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // EVITAR EVENTOS DUPLICADOS
        viewModel.IntercambioGuardado -= OnIntercambioGuardado;
    }
}
