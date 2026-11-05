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

        // Resumen con los datos reales guardados en memoria
        ContadorPrestados.Text = DatosObjetos.Prestamos
            .Count(p => p.EstadoActual == "Prestado").ToString();

        ContadorDevueltos.Text = DatosObjetos.Prestamos
            .Count(p => p.EstadoActual == "Devuelto").ToString();

        ContadorIntercambios.Text = DatosObjetos.Intercambios.Count.ToString();
    }

    private async void OnPrestamosTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Prestamos");
    }

    private async void OnIntercambioTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Intercambios");
    }

    private async void OnObjetosTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Objetos");
    }

    private async void OnPersonasTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//Personas");
    }

    private async void OnNuevoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("PrestamoForm");
    }

    private async void OnSalirClicked(object? sender, EventArgs e)
    {
        await AppShell.CerrarSesionAsync();
    }

    private async void OnPersonasTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Personas");
    }

}