
using Proyecto1.ViewModels;

namespace Proyecto1.Views;

public partial class RegistroPage : ContentPage
{
    public RegistroPage()
    {
        InitializeComponent();

        BindingContext = new RegistroViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await AnimarEntradaAsync();
    }

    private async Task AnimarEntradaAsync()
    {
        VisualElement[] elementos =
        {
            LogoBorder,
            TituloStack,
            TarjetaRegistro
        };

        foreach (var elemento in elementos)
        {
            elemento.Opacity = 0;
            elemento.TranslationY = 30;
        }

        var tareas = new List<Task>();

        for (int i = 0; i < elementos.Length; i++)
        {
            tareas.Add(
                AparecerAsync(elementos[i], i * 130)
            );
        }

        await Task.WhenAll(tareas);
    }

    private static async Task AparecerAsync(
        VisualElement elemento,
        int retrasoMs)
    {
        await Task.Delay(retrasoMs);

        await Task.WhenAll(
            elemento.FadeToAsync(
                1, 450, Easing.CubicOut),

            elemento.TranslateToAsync(
                0, 0, 450, Easing.CubicOut)
        );
    }
}
