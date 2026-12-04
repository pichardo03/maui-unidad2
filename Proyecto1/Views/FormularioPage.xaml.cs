
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class FormularioPage : ContentPage
{
    private readonly FormularioViewModel viewModel;

    private bool eliminando = false;

    public FormularioPage()
    {
        InitializeComponent();

        // CONECTAR EL VIEWMODEL
        viewModel = new FormularioViewModel();

        BindingContext = viewModel;
    }

    // ==========================================
    // AL MOSTRAR LA PANTALLA
    // ==========================================

    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.ObjetoGuardado -= OnObjetoGuardado;
        viewModel.ObjetoGuardado += OnObjetoGuardado;

        viewModel.AvisoSolicitado -= OnAvisoSolicitado;
        viewModel.AvisoSolicitado += OnAvisoSolicitado;
    }

    // ==========================================
    // CONFIRMACIÓN DE GUARDADO
    // ==========================================

    private async void OnObjetoGuardado(
        object? sender, string nombre)
    {
        bool esEdicion = viewModel.EsEdicion;

        await DisplayAlertAsync(
            esEdicion
                ? "Objeto actualizado"
                : "Objeto agregado",

            esEdicion
                ? $"{nombre} fue actualizado correctamente."
                : $"{nombre} fue guardado correctamente.",

            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    // ==========================================
    // AVISOS DE CÁMARA, GALERÍA Y SQLITE
    // ==========================================

    private async void OnAvisoSolicitado(
        object? sender, string mensaje)
    {
        await DisplayAlertAsync(
            "Aviso",
            mensaje,
            "Aceptar");
    }

    // ==========================================
    // ELIMINAR OBJETO DE SQLITE
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando || viewModel.EstaGuardando)
            return;

        eliminando = true;

        try
        {
            bool confirmar = await DisplayAlertAsync(
                "Eliminar objeto",

                $"¿Seguro que deseas eliminar " +
                $"\"{viewModel.NombreRegistro}\"? " +
                "Esta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // ELIMINACIÓN ASÍNCRONA EN SQLITE

            var resultado =
                await viewModel.EliminarAsync();

            if (!resultado.Exito)
            {
                await DisplayAlertAsync(
                    "No se pudo eliminar",
                    resultado.Mensaje,
                    "Aceptar");

                return;
            }

            // CONFIRMAR ELIMINACIÓN

            await DisplayAlertAsync(
                "Objeto eliminado",
                "El objeto fue eliminado correctamente.",
                "Aceptar");

            // REGRESAR AL LISTADO

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Error",
                "Ocurrió un error durante la operación.",
                "Aceptar");
        }
        finally
        {
            eliminando = false;
        }
    }

    // ==========================================
    // AL SALIR DE LA PANTALLA
    // ==========================================

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        viewModel.ObjetoGuardado -= OnObjetoGuardado;
        viewModel.AvisoSolicitado -= OnAvisoSolicitado;
    }
}
