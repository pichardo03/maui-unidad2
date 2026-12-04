
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class IntercambioFormPage : ContentPage
{
    private readonly IntercambioFormViewModel viewModel;

    private bool eliminando = false;
    private bool regresando = false;

    public IntercambioFormPage()
    {
        InitializeComponent();

        // CREAR Y CONECTAR VIEWMODEL

        viewModel = new IntercambioFormViewModel();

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

        viewModel.IntercambioGuardado -=
            OnIntercambioGuardado;

        viewModel.IntercambioGuardado +=
            OnIntercambioGuardado;

        // CARGAR OBJETOS Y PERSONAS DESDE SQLITE

        await viewModel.ActualizarDatosAsync();
    }

    // ==========================================
    // CONFIRMACIÓN DE GUARDADO
    // ==========================================

    private async void OnIntercambioGuardado(
        object? sender, string mensaje)
    {
        if (regresando)
            return;

        regresando = true;

        try
        {
            // MOSTRAR CONFIRMACIÓN

            await DisplayAlertAsync(
                viewModel.EsEdicion
                    ? "Intercambio actualizado"
                    : "Intercambio creado",

                mensaje,

                "Aceptar");

            // REGRESAR AL LISTADO

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Aviso",
                "El intercambio fue guardado, pero " +
                "no se pudo regresar al listado.",
                "Aceptar");
        }
        finally
        {
            regresando = false;
        }
    }

    // ==========================================
    // ELIMINAR INTERCAMBIO DESDE SQLITE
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
                "Eliminar intercambio",

                $"¿Seguro que deseas eliminar el intercambio " +
                $"de {viewModel.NombreRegistro}?\n\n" +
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

            // CONFIRMAR ELIMINACIÓN EXITOSA

            await DisplayAlertAsync(
                "Intercambio eliminado",
                "El intercambio fue eliminado correctamente.",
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

        viewModel.IntercambioGuardado -=
            OnIntercambioGuardado;
    }
}
