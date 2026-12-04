
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class PrincipalPage : ContentPage
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private bool cargando = false;
    private bool navegando = false;

    public PrincipalPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // AL MOSTRAR LA PANTALLA PRINCIPAL
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ActualizarContadoresAsync();
    }

    // ==========================================
    // ACTUALIZAR CONTADORES DESDE SQLITE
    // ==========================================

    private async Task ActualizarContadoresAsync()
    {
        if (cargando)
            return;

        cargando = true;

        try
        {
            // INICIALIZAR BASE DE DATOS

            await _database.InicializarAsync();

            // OBTENER PRÉSTAMOS E INTERCAMBIOS

            var prestamos =
                await _database.ObtenerPrestamosAsync();

            var intercambios =
                await _database.ObtenerIntercambiosAsync();

            // CONTADOR DE PRÉSTAMOS ACTIVOS
            // INCLUYE LOS PRÉSTAMOS ATRASADOS

            ContadorPrestados.Text = prestamos
                .Count(p => !p.YaDevuelto)
                .ToString();

            // CONTADOR DE PRÉSTAMOS DEVUELTOS

            ContadorDevueltos.Text = prestamos
                .Count(p => p.YaDevuelto)
                .ToString();

            // CONTADOR DE INTERCAMBIOS

            ContadorIntercambios.Text =
                intercambios.Count.ToString();
        }
        catch (Exception ex)
        {
            ContadorPrestados.Text = "--";
            ContadorDevueltos.Text = "--";
            ContadorIntercambios.Text = "--";

            await DisplayAlertAsync(
                "Error",
                "No se pudieron actualizar los contadores: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            cargando = false;
        }
    }

    // ==========================================
    // NAVEGACIÓN SEGURA
    // ==========================================

    private async Task NavegarAsync(string ruta)
    {
        if (navegando)
            return;

        navegando = true;

        try
        {
            await Shell.Current.GoToAsync(ruta);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir la pantalla: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // ABRIR PRÉSTAMOS
    // ==========================================

    private async void OnPrestamosTapped(
        object? sender, TappedEventArgs e)
    {
        await NavegarAsync("//Prestamos");
    }

    // ==========================================
    // ABRIR INTERCAMBIOS
    // ==========================================

    private async void OnIntercambioTapped(
        object? sender, TappedEventArgs e)
    {
        await NavegarAsync("//Intercambios");
    }

    // ==========================================
    // ABRIR OBJETOS
    // ==========================================

    private async void OnObjetosTapped(
        object? sender, TappedEventArgs e)
    {
        await NavegarAsync("//Objetos");
    }

    // ==========================================
    // ABRIR PERSONAS
    // ==========================================

    private async void OnPersonasTapped(
        object? sender, TappedEventArgs e)
    {
        await NavegarAsync("//Personas");
    }

    // ==========================================
    // CREAR NUEVO PRÉSTAMO
    // ==========================================

    private async void OnNuevoClicked(
        object? sender, EventArgs e)
    {
        await NavegarAsync("PrestamoForm");
    }

    // ==========================================
    // CERRAR SESIÓN
    // ==========================================

    private async void OnSalirClicked(
        object? sender, EventArgs e)
    {
        if (navegando)
            return;

        navegando = true;

        try
        {
            await AppShell.CerrarSesionAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo cerrar la sesión: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }
}
