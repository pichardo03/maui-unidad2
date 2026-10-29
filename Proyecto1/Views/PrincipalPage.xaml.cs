namespace Proyecto1.Views;

public partial class PrincipalPage : ContentPage
{
    public PrincipalPage()
    {
        InitializeComponent();
    }

 
    private async void OnPrestamosTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Lista?tipo=Prestamo");
    }

  
    private async void OnIntercambioTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Lista?tipo=Intercambio");
    }


    private async void OnObjetosTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Formulario");
    }

    private async void OnNuevoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Formulario");
    }

    private async void OnSalirClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Login");
    }

    private async void OnPersonasTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("Personas");
    }

}