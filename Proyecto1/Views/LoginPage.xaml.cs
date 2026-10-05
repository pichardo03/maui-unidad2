namespace Proyecto1.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnEntrarClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Principal");
    }
}