namespace Proyecto1.Views;

public partial class LoginPage : ContentPage
{
    // Credenciales fijas (en código), como pide la Actividad 3
    private const string UsuarioValido = "admin";
    private const string ClaveValida = "1234";

    // Colores del borde de los campos
    private static readonly Brush BordeNormal = new SolidColorBrush(Color.FromArgb("#CBD5E1"));
    private static readonly Brush BordeEnfocado = new SolidColorBrush(Color.FromArgb("#2563EB"));
    private static readonly Brush BordeError = new SolidColorBrush(Color.FromArgb("#DC2626"));

    private bool _entrando;

    public LoginPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Al volver desde "Cerrar sesión" el formulario queda limpio
        UsuarioEntry.Text = "";
        ClaveEntry.Text = "";
        ClaveEntry.IsPassword = true;
        BotonOjo.Text = "👁";
        LimpiarErrores();

        _entrando = false;
        SetCargando(false);
        Opacity = 1;

        await AnimarEntradaAsync();
    }

    // ---------- ANIMACIONES (solo presentación) ----------

    private async Task AnimarEntradaAsync()
    {
        VisualElement[] elementos = { LogoBorder, TituloStack, TarjetaLogin };

        foreach (var el in elementos)
        {
            el.Opacity = 0;
            el.TranslationY = 30;
        }

        var tareas = new List<Task>();
        for (int i = 0; i < elementos.Length; i++)
            tareas.Add(AparecerAsync(elementos[i], i * 130));

        await Task.WhenAll(tareas);
    }

    private static async Task AparecerAsync(VisualElement elemento, int retrasoMs)
    {
        await Task.Delay(retrasoMs);

        await Task.WhenAll(
            elemento.FadeTo(1, 450, Easing.CubicOut),
            elemento.TranslateTo(0, 0, 450, Easing.CubicOut));
    }

    // Pequeño "temblor" de la tarjeta cuando hay un error
    private async Task TemblarAsync()
    {
        foreach (double dx in new double[] { -10, 10, -8, 8, -4, 4, 0 })
            await TarjetaLogin.TranslateTo(dx, 0, 45);
    }

    private void OnEntrarPressed(object? sender, EventArgs e)
        => _ = BotonEntrar.ScaleTo(0.96, 80, Easing.CubicOut);

    private void OnEntrarReleased(object? sender, EventArgs e)
        => _ = BotonEntrar.ScaleTo(1, 120, Easing.CubicOut);

    // ---------- CAMPOS ----------

    private void OnCampoFocused(object? sender, FocusEventArgs e)
    {
        var borde = sender == UsuarioEntry ? BordeUsuario : BordeClave;
        borde.Stroke = BordeEnfocado;
    }

    private void OnCampoUnfocused(object? sender, FocusEventArgs e)
    {
        var borde = sender == UsuarioEntry ? BordeUsuario : BordeClave;
        borde.Stroke = BordeNormal;
    }

    private void OnOjoClicked(object? sender, EventArgs e)
    {
        ClaveEntry.IsPassword = !ClaveEntry.IsPassword;
        BotonOjo.Text = ClaveEntry.IsPassword ? "👁" : "🙈";
    }

    // ---------- INICIO DE SESIÓN ----------

    private async void OnEntrarClicked(object? sender, EventArgs e)
    {
        if (_entrando)
            return;

        LimpiarErrores();

        string usuario = UsuarioEntry.Text?.Trim() ?? "";
        string clave = ClaveEntry.Text ?? "";

        // Errores inline debajo de cada campo
        bool hayError = false;

        if (usuario.Length == 0)
        {
            MostrarErrorCampo(ErrorUsuarioLabel, BordeUsuario, "Escribe tu usuario.");
            hayError = true;
        }

        if (clave.Length == 0)
        {
            MostrarErrorCampo(ErrorClaveLabel, BordeClave, "Escribe tu contraseña.");
            hayError = true;
        }

        if (hayError)
        {
            await TemblarAsync();
            return;
        }

        _entrando = true;
        SetCargando(true);

        // Breve pausa para que se vea el indicador de carga
        await Task.Delay(600);

        if (usuario == UsuarioValido && clave == ClaveValida)
        {
            // El menú lateral solo se activa después del login
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;

            // Desvanecido antes de pasar al Inicio
            await this.FadeTo(0, 250, Easing.CubicIn);

            await Shell.Current.GoToAsync("//Principal");
        }
        else
        {
            SetCargando(false);
            _entrando = false;

            MostrarError("Usuario o contraseña incorrectos.");
            ClaveEntry.Text = "";
            BordeUsuario.Stroke = BordeError;
            BordeClave.Stroke = BordeError;

            await TemblarAsync();
        }
    }

    // ---------- AYUDAS ----------

    private void SetCargando(bool cargando)
    {
        Cargando.IsVisible = cargando;
        Cargando.IsRunning = cargando;
        BotonEntrar.Text = cargando ? "" : "Entrar";
        BotonEntrar.IsEnabled = !cargando;
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }

    private static void MostrarErrorCampo(Label etiqueta, Border borde, string mensaje)
    {
        etiqueta.Text = mensaje;
        etiqueta.IsVisible = true;
        borde.Stroke = BordeError;
    }

    private void LimpiarErrores()
    {
        ErrorLabel.IsVisible = false;
        ErrorUsuarioLabel.IsVisible = false;
        ErrorClaveLabel.IsVisible = false;
        BordeUsuario.Stroke = BordeNormal;
        BordeClave.Stroke = BordeNormal;
    }
}