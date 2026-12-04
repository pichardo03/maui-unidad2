
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class PrestamoFormPage : ContentPage
{
    private readonly PrestamoFormViewModel viewModel;

    private bool eliminando = false;
    private bool regresando = false;

    public PrestamoFormPage()
    {
        InitializeComponent();

        // CONECTAR EL VIEWMODEL

        viewModel = new PrestamoFormViewModel();

        BindingContext = viewModel;
    }

    // ==========================================
    // AL MOSTRAR EL FORMULARIO
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        regresando = false;

        // EVITAR EVENTOS DUPLICADOS

        viewModel.PrestamoGuardado -= OnPrestamoGuardado;
        viewModel.PrestamoGuardado += OnPrestamoGuardado;

        // CARGAR OBJETOS Y PERSONAS DESDE SQLITE

        await viewModel.ActualizarDatosAsync();
    }

    // ==========================================
    // CONFIRMACIÓN DE GUARDADO
    // ==========================================

    private async void OnPrestamoGuardado(
        object? sender, string mensaje)
    {
        if (regresando)
            return;

        regresando = true;

        try
        {
            await DisplayAlertAsync(
                viewModel.EsEdicion
                    ? "Préstamo actualizado"
                    : "Préstamo creado",

                mensaje,

                "Aceptar");

            // REGRESAR AL LISTADO

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Aviso",
                "El préstamo fue guardado, pero no se pudo regresar al listado.",
                "Aceptar");
        }
        finally
        {
            regresando = false;
        }
    }

    // ==========================================
    // ELIMINAR PRÉSTAMO DESDE SQLITE
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando ||
            regresando ||
            viewModel.EstaGuardando ||
            viewModel.EstaCargando)
        {
            return;
        }

        eliminando = true;

        try
        {
            // SOLICITAR CONFIRMACIÓN

            bool confirmar = await DisplayAlertAsync(
                "Eliminar préstamo",

                $"¿Seguro que deseas eliminar el préstamo " +
                $"de {viewModel.NombreRegistro}?\n\n" +
                "Si el préstamo todavía está activo, " +
                "las unidades regresarán al inventario.\n\n" +
                "Esta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // ELIMINAR DESDE SQLITE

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
                "Préstamo eliminado",
                "El préstamo fue eliminado correctamente.",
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
    // AL SALIR DEL FORMULARIO
    // ==========================================

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // EVITAR EVENTOS DUPLICADOS

        viewModel.PrestamoGuardado -= OnPrestamoGuardado;
    }
}
