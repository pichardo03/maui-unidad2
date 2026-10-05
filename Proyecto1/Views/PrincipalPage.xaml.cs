namespace Proyecto1.Views;

public partial class PrincipalPage : ContentPage
{
    public PrincipalPage()
    {
        InitializeComponent();
    }

    private async void OnPrestamosTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Lista");
    }

    private async void OnNuevoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Formulario");
    }

    private async void OnSalirClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Login");
    }
}