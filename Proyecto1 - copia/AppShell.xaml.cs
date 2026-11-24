using Proyecto1.Views;

namespace Proyecto1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pantallas de formulario (se abren encima de la lista)
        Routing.RegisterRoute("Formulario", typeof(Views.FormularioPage));
        Routing.RegisterRoute("Personas", typeof(PersonasPage));
        Routing.RegisterRoute("PersonaForm", typeof(Views.PersonaFormPage));
        Routing.RegisterRoute("PrestamoForm", typeof(Views.PrestamoFormPage));
        Routing.RegisterRoute("IntercambioForm", typeof(Views.IntercambioFormPage));
    }

    // Cierra la sesión: oculta el menú lateral y vuelve al login
    public static async Task CerrarSesionAsync()
    {
        Shell.Current.FlyoutIsPresented = false;
        Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
        await Shell.Current.GoToAsync("//Login");
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        await CerrarSesionAsync();
    }
}
