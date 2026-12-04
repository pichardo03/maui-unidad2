
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class IntercambiosPage : ContentPage
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private bool cargando = false;
    private bool eliminando = false;
    private bool navegando = false;

    public IntercambiosPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // CARGAR INTERCAMBIOS AL MOSTRAR LA PÁGINA
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarIntercambiosAsync();
    }

    // ==========================================
    // OBTENER INTERCAMBIOS DESDE SQLITE
    // ==========================================

    private async Task CargarIntercambiosAsync()
    {
        if (cargando)
            return;

        cargando = true;

        try
        {
            // INICIALIZACIÓN DIFERIDA DE SQLITE

            await _database.InicializarAsync();

            // OBTENER INTERCAMBIOS REGISTRADOS

            var intercambios =
                await _database.ObtenerIntercambiosAsync();

            // MOSTRAR PRIMERO LOS MÁS RECIENTES

            ListaIntercambios.ItemsSource = intercambios
                .OrderByDescending(x => x.Fecha)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar los intercambios: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            cargando = false;
        }
    }

    // ==========================================
    // REGISTRAR NUEVO INTERCAMBIO
    // ==========================================

    private async void OnNuevoClicked(
        object? sender, EventArgs e)
    {
        if (navegando || eliminando || cargando)
            return;

        navegando = true;

        try
        {
            await Shell.Current.GoToAsync(
                "IntercambioForm");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir el formulario: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // EDITAR INTERCAMBIO EXISTENTE
    // ==========================================

    private async void OnIntercambioTapped(
        object? sender, TappedEventArgs e)
    {
        if (navegando || eliminando || cargando)
            return;

        if (sender is not BindableObject vista ||
            vista.BindingContext is not Intercambio intercambio)
        {
            return;
        }

        navegando = true;

        try
        {
            // OBTENER INFORMACIÓN ACTUALIZADA

            var intercambios =
                await _database.ObtenerIntercambiosAsync();

            var intercambioActualizado = intercambios
                .FirstOrDefault(x => x.Id == intercambio.Id);

            if (intercambioActualizado == null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "Este intercambio ya no existe.",
                    "Aceptar");

                await CargarIntercambiosAsync();

                return;
            }

            // ABRIR FORMULARIO EN MODO EDICIÓN

            await Shell.Current.GoToAsync(
                "IntercambioForm",
                new ShellNavigationQueryParameters
                {
                    { "Intercambio", intercambioActualizado }
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir el intercambio: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // ELIMINAR INTERCAMBIO DESDE SQLITE
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando || navegando || cargando)
            return;

        if (sender is not Button boton ||
            boton.BindingContext is not Intercambio intercambio)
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
                $"de {intercambio.NombreOfrecido} por " +
                $"{intercambio.ObjetoRecibido}?\n\n" +
                "Esta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // ELIMINAR PERMANENTEMENTE DE SQLITE

            await _database.EliminarIntercambioAsync(
                intercambio.Id);

            // ACTUALIZAR LISTADO

            await CargarIntercambiosAsync();

            // CONFIRMAR ELIMINACIÓN

            await DisplayAlertAsync(
                "Intercambio eliminado",
                "El intercambio fue eliminado correctamente.",
                "Aceptar");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                ex.Message,
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo eliminar el intercambio: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            eliminando = false;
        }
    }
}
