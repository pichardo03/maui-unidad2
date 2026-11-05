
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
            "Objeto agregado",
            $"{nombre} fue guardado correctamente.",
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

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        viewModel.ObjetoGuardado -= OnObjetoGuardado;
        viewModel.AvisoSolicitado -= OnAvisoSolicitado;
    }
}
