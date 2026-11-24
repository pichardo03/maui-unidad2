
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
            viewModel.EsEdicion ? "Intercambio actualizado" : "Intercambio creado",
            mensaje,
            "Aceptar");

        // REGRESAR AL LISTADO
        await Shell.Current.GoToAsync("..");
    }

    // ELIMINAR: primero se pide confirmación, luego se borra y se regresa al listado
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Eliminar intercambio",
            $"¿Seguro que deseas eliminar el intercambio de {viewModel.NombreRegistro}? Esta acción no se puede deshacer.",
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

        // EVITAR EVENTOS DUPLICADOS
        viewModel.IntercambioGuardado -= OnIntercambioGuardado;
    }
}
