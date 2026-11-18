
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class PrincipalPage : ContentPage
{
    public PrincipalPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // ACTUALIZAR CONTADORES
        ContadorPrestados.Text = DatosObjetos.Prestamos
            .Count(p => p.EstadoActual == "Prestado")
            .ToString();

        ContadorDevueltos.Text = DatosObjetos.Prestamos
            .Count(p => p.EstadoActual == "Devuelto")
            .ToString();

        ContadorIntercambios.Text =
            DatosObjetos.Intercambios.Count.ToString();
    }

    // ABRIR PRÉSTAMOS
    private async void OnPrestamosTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Prestamos");
    }

    // ABRIR INTERCAMBIOS
    private async void OnIntercambioTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Intercambios");
    }

    // ABRIR OBJETOS
    private async void OnObjetosTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Objetos");
    }

    // ABRIR PERSONAS
    private async void OnPersonasTapped(
        object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Personas");
    }

    // CREAR NUEVO PRÉSTAMO
    private async void OnNuevoClicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("PrestamoForm");
    }

    // CERRAR SESIÓN
    private async void OnSalirClicked(
        object? sender, EventArgs e)
    {
        await AppShell.CerrarSesionAsync();
    }
}
