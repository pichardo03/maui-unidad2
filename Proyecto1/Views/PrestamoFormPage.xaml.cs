
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class PrestamoFormPage : ContentPage
{
    private readonly PrestamoFormViewModel viewModel;

    public PrestamoFormPage()
    {
        InitializeComponent();

        // CONECTAR EL VIEWMODEL
        viewModel = new PrestamoFormViewModel();

        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // ACTUALIZAR OBJETOS Y PERSONAS
        viewModel.ActualizarDatos();

        // ESCUCHAR EL GUARDADO EXITOSO
        viewModel.PrestamoGuardado -= OnPrestamoGuardado;
        viewModel.PrestamoGuardado += OnPrestamoGuardado;
    }

    private async void OnPrestamoGuardado(
        object? sender, string mensaje)
    {
        // MOSTRAR ALERTA DE ÉXITO
        await DisplayAlertAsync(
            viewModel.EsEdicion ? "Préstamo actualizado" : "Préstamo creado",
            mensaje,
            "Aceptar");

        // REGRESAR AL LISTADO
        await Shell.Current.GoToAsync("..");
    }

    // ELIMINAR: primero se pide confirmación, luego se borra y se regresa al listado
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Eliminar préstamo",
            $"¿Seguro que deseas eliminar el préstamo de {viewModel.NombreRegistro}? Esta acción no se puede deshacer.",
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
        viewModel.PrestamoGuardado -= OnPrestamoGuardado;
    }
}
