namespace Proyecto1.Views;

public partial class LoginPage : ContentPage
{
    // Credenciales fijas (en código), como pide la Actividad 3
    private const string UsuarioValido = "admin";
    private const string ClaveValida = "1234";

    public LoginPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Al volver desde "Cerrar sesión" el formulario queda limpio
        UsuarioEntry.Text = "";
        ClaveEntry.Text = "";
        ErrorLabel.IsVisible = false;
    }

    private async void OnEntrarClicked(object? sender, EventArgs e)
    {
        string usuario = UsuarioEntry.Text?.Trim() ?? "";
        string clave = ClaveEntry.Text ?? "";

        if (usuario.Length == 0 || clave.Length == 0)
        {
            MostrarError("Escribe tu usuario y tu contraseña.");
            return;
        }

        if (usuario == UsuarioValido && clave == ClaveValida)
        {
            ErrorLabel.IsVisible = false;

            // El menú lateral solo se activa después del login
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;

            await Shell.Current.GoToAsync("//Principal");
        }
        else
        {
            MostrarError("Usuario o contraseña incorrectos.");
            ClaveEntry.Text = "";
        }
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
