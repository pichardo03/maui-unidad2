
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class ListaPage : ContentPage
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private bool cargando = false;
    private bool eliminando = false;
    private bool navegando = false;

    public ListaPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // CARGAR OBJETOS AL MOSTRAR LA PANTALLA
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarObjetosAsync();
    }

    // ==========================================
    // OBTENER OBJETOS DESDE SQLITE
    // ==========================================

    private async Task CargarObjetosAsync()
    {
        if (cargando)
            return;

        cargando = true;

        try
        {
            // Inicialización diferida de SQLite
            await _database.InicializarAsync();

            // Obtener los objetos guardados
            var objetos =
                await _database.ObtenerObjetosAsync();

            // Ordenar alfabéticamente
            ListaObjetos.ItemsSource = objetos
                .OrderBy(x => x.Nombre)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar los objetos: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            cargando = false;
        }
    }

    // ==========================================
    // CREAR NUEVO OBJETO
    // ==========================================

    private async void OnNuevoClicked(
        object? sender, EventArgs e)
    {
        if (navegando || eliminando || cargando)
            return;

        navegando = true;

        try
        {
            await Shell.Current.GoToAsync("Formulario");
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
    // EDITAR OBJETO EXISTENTE
    // ==========================================

    private async void OnObjetoTapped(
        object? sender, TappedEventArgs e)
    {
        if (navegando || eliminando || cargando)
            return;

        if (sender is not BindableObject vista ||
            vista.BindingContext is not ObjetoItem objeto)
            return;

        navegando = true;

        try
        {
            // Obtener la información actualizada
            // directamente desde SQLite

            var objetoActualizado =
                await _database.ObtenerObjetoAsync(
                    objeto.Id);

            if (objetoActualizado == null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "Este objeto ya no existe.",
                    "Aceptar");

                await CargarObjetosAsync();

                return;
            }

            // Abrir el formulario en modo edición

            await Shell.Current.GoToAsync(
                "Formulario",
                new ShellNavigationQueryParameters
                {
                    { "Objeto", objetoActualizado }
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir el objeto: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // ELIMINAR OBJETO DESDE EL LISTADO
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando || cargando || navegando)
            return;

        if (sender is not Button boton ||
            boton.BindingContext is not ObjetoItem objeto)
            return;

        eliminando = true;

        try
        {
            bool confirmar = await DisplayAlertAsync(
                "Eliminar objeto",

                $"¿Seguro que deseas eliminar " +
                $"\"{objeto.Nombre}\"? " +
                "Esta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // Eliminar permanentemente desde SQLite

            await _database.EliminarObjetoAsync(
                objeto.Id);

            // Actualizar el listado

            await CargarObjetosAsync();

            // Confirmación

            await DisplayAlertAsync(
                "Objeto eliminado",
                $"{objeto.Nombre} fue eliminado correctamente.",
                "Aceptar");
        }
        catch (InvalidOperationException ex)
        {
            // Protección de objetos relacionados
            // con préstamos o intercambios

            await DisplayAlertAsync(
                "No se pudo eliminar",
                ex.Message,
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo eliminar el objeto: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            eliminando = false;
        }
    }
}
