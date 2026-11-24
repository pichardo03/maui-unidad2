
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class FormularioPage : ContentPage
{
    private readonly FormularioViewModel viewModel;

    public FormularioPage()
    {
        InitializeComponent();

        // CONECTAR EL VIEWMODEL
        viewModel = new FormularioViewModel();

        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.ObjetoGuardado -= OnObjetoGuardado;
        viewModel.ObjetoGuardado += OnObjetoGuardado;

        viewModel.AvisoSolicitado -= OnAvisoSolicitado;
        viewModel.AvisoSolicitado += OnAvisoSolicitado;
    }

    // CONFIRMACIÓN DE GUARDADO
    private async void OnObjetoGuardado(
        object? sender, string nombre)
    {
        await DisplayAlertAsync(
            viewModel.EsEdicion ? "Objeto actualizado" : "Objeto agregado",
            viewModel.EsEdicion
                ? $"{nombre} fue actualizado correctamente."
                : $"{nombre} fue guardado correctamente.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    // AVISOS DE CÁMARA O GALERÍA
    private async void OnAvisoSolicitado(
        object? sender, string mensaje)
    {
        await DisplayAlertAsync(
            "Aviso",
            mensaje,
            "Aceptar");
    }

    // ELIMINAR: primero se pide confirmación, luego se borra y se regresa al listado
    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlertAsync(
            "Eliminar objeto",
            $"¿Seguro que deseas eliminar \"{viewModel.NombreRegistro}\"? Esta acción no se puede deshacer.",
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

        viewModel.ObjetoGuardado -= OnObjetoGuardado;
        viewModel.AvisoSolicitado -= OnAvisoSolicitado;
    }
}
