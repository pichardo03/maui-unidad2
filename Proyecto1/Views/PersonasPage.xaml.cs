
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class PersonasPage : ContentPage
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private bool cargando = false;
    private bool eliminando = false;
    private bool navegando = false;

    public PersonasPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // CARGAR PERSONAS AL MOSTRAR LA PANTALLA
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarPersonasAsync();
    }

    // ==========================================
    // OBTENER PERSONAS DESDE SQLITE
    // ==========================================

    private async Task CargarPersonasAsync()
    {
        if (cargando)
            return;

        cargando = true;

        try
        {
            // Inicialización diferida de SQLite

            await _database.InicializarAsync();

            // Obtener las personas registradas

            var personas =
                await _database.ObtenerPersonasAsync();

            // Ordenar alfabéticamente

            ListaPersonas.ItemsSource = personas
                .OrderBy(x => x.Nombre)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar las personas: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            cargando = false;
        }
    }

    // ==========================================
    // REGISTRAR NUEVA PERSONA
    // ==========================================

    private async void OnNuevaClicked(
        object? sender, EventArgs e)
    {
        if (navegando || eliminando || cargando)
            return;

        navegando = true;

        try
        {
            await Shell.Current.GoToAsync(
                "PersonaForm");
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
    // EDITAR PERSONA EXISTENTE
    // ==========================================

    private async void OnPersonaTapped(
        object? sender, TappedEventArgs e)
    {
        if (navegando || eliminando || cargando)
            return;

        if (sender is not BindableObject vista ||
            vista.BindingContext is not Persona persona)
            return;

        navegando = true;

        try
        {
            // Obtener los datos actualizados de SQLite

            var personaActualizada =
                await _database.ObtenerPersonaAsync(
                    persona.Id);

            if (personaActualizada == null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "Esta persona ya no existe.",
                    "Aceptar");

                await CargarPersonasAsync();

                return;
            }

            // Abrir formulario en modo edición

            await Shell.Current.GoToAsync(
                "PersonaForm",
                new ShellNavigationQueryParameters
                {
                    { "Persona", personaActualizada }
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir la persona: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // ELIMINAR PERSONA DESDE EL LISTADO
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando || cargando || navegando)
            return;

        if (sender is not Button boton ||
            boton.BindingContext is not Persona persona)
            return;

        eliminando = true;

        try
        {
            // Solicitar confirmación

            bool confirmar = await DisplayAlertAsync(
                "Eliminar persona",

                $"¿Seguro que deseas eliminar a " +
                $"\"{persona.Nombre}\"? " +
                "Esta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // Eliminar permanentemente de SQLite

            await _database.EliminarPersonaAsync(
                persona.Id);

            // Actualizar el listado

            await CargarPersonasAsync();

            // Confirmar eliminación

            await DisplayAlertAsync(
                "Persona eliminada",
                $"{persona.Nombre} fue eliminada correctamente.",
                "Aceptar");
        }
        catch (InvalidOperationException ex)
        {
            // Protección de personas relacionadas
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
                "No se pudo eliminar la persona: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            eliminando = false;
        }
    }
}
