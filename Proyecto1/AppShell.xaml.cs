
using Proyecto1.Views;
using Proyecto1.Services;

namespace Proyecto1;

public partial class AppShell : Shell
{
    private readonly AuthService _auth =
        AuthService.Instancia;

    public AppShell()
    {
        InitializeComponent();

        // Desactivar el menú antes de iniciar sesión
        FlyoutBehavior = FlyoutBehavior.Disabled;

        // ==========================================
        // RUTAS DE AUTENTICACIÓN
        // ==========================================

        Routing.RegisterRoute(
            "RegistroPage",
            typeof(RegistroPage));

        // ==========================================
        // RUTAS DE FORMULARIOS
        // ==========================================

        Routing.RegisterRoute(
            "Formulario",
            typeof(FormularioPage));

        Routing.RegisterRoute(
            "PersonaForm",
            typeof(PersonaFormPage));

        Routing.RegisterRoute(
            "PrestamoForm",
            typeof(PrestamoFormPage));

        Routing.RegisterRoute(
            "IntercambioForm",
            typeof(IntercambioFormPage));
    }

    // ==========================================
    // PROTECCIÓN DE NAVEGACIÓN
    // ==========================================

    protected override void OnNavigating(
        ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        // Si existe una sesión, permitir navegación
        if (_auth.SesionIniciada)
            return;

        string ruta =
            args.Target.Location.OriginalString;

        string[] segmentos = ruta.Split(
            '/',
            StringSplitOptions.RemoveEmptyEntries);

        string destino = segmentos.LastOrDefault() ?? "";

        // Pantallas permitidas sin iniciar sesión
        bool rutaPermitida =
            destino == "Login" ||
            destino == "RegistroPage";

        if (!rutaPermitida && args.CanCancel)
        {
            args.Cancel();
        }
    }

    // ==========================================
    // CERRAR SESIÓN
    // ==========================================

    public static async Task CerrarSesionAsync()
    {
        // Eliminar la sesión del usuario actual
        AuthService.Instancia.CerrarSesion();

        // Cerrar y desactivar el menú lateral
        Shell.Current.FlyoutIsPresented = false;

        Shell.Current.FlyoutBehavior =
            FlyoutBehavior.Disabled;

        // Regresar al inicio de sesión
        await Shell.Current.GoToAsync("//Login");
    }

    private async void OnCerrarSesionClicked(
        object? sender,
        EventArgs e)
    {
        bool confirmar =
            await DisplayAlertAsync(
                "Cerrar sesión",
                "¿Estás seguro de que deseas cerrar sesión?",
                "Sí, cerrar sesión",
                "Cancelar");

        if (!confirmar)
            return;

        await CerrarSesionAsync();
    }
}
