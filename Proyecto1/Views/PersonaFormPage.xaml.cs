
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class PersonaFormPage : ContentPage
{
    private readonly PersonaFormViewModel viewModel;

    private bool eliminando = false;

    public PersonaFormPage()
    {
        InitializeComponent();

        // CREAR Y CONECTAR EL VIEWMODEL

        viewModel = new PersonaFormViewModel();

        BindingContext = viewModel;
    }

    // ==========================================
    // AL MOSTRAR LA PANTALLA
    // ==========================================

    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.PersonaGuardada -= OnPersonaGuardada;
        viewModel.PersonaGuardada += OnPersonaGuardada;
    }

    // ==========================================
    // CONFIRMACIÓN DE GUARDADO
    // ==========================================

    private async void OnPersonaGuardada(
        object? sender, string nombre)
    {
        bool esEdicion = viewModel.EsEdicion;

        await DisplayAlertAsync(
            esEdicion
                ? "Persona actualizada"
                : "Persona agregada",

            esEdicion
                ? $"{nombre} fue actualizada correctamente."
                : $"{nombre} fue guardada correctamente.",

            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    // ==========================================
    // ELIMINAR PERSONA DE SQLITE
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando || viewModel.EstaGuardando)
            return;

        eliminando = true;

        try
        {
            // SOLICITAR CONFIRMACIÓN

            bool confirmar = await DisplayAlertAsync(
                "Eliminar persona",

                $"¿Seguro que deseas eliminar a " +
                $"\"{viewModel.NombreRegistro}\"? " +
                "Esta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // ELIMINAR PERSONA DE SQLITE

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
                "Persona eliminada",
                "La persona fue eliminada correctamente.",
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

        viewModel.PersonaGuardada -= OnPersonaGuardada;
    }
}
