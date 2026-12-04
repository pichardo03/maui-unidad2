
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _auth =
        AuthService.Instancia;

    // Colores de los campos
    private static readonly Brush BordeNormal =
        new SolidColorBrush(Color.FromArgb("#CBD5E1"));

    private static readonly Brush BordeEnfocado =
        new SolidColorBrush(Color.FromArgb("#2563EB"));

    private static readonly Brush BordeError =
        new SolidColorBrush(Color.FromArgb("#DC2626"));

    private bool _entrando;
    private bool _abriendoRegistro;

    public LoginPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Desactivar el menú antes de iniciar sesión
        if (Shell.Current != null)
        {
            Shell.Current.FlyoutBehavior =
                FlyoutBehavior.Disabled;
        }

        _auth.CerrarSesion();

        UsuarioEntry.Text = "";
        ClaveEntry.Text = "";

        ClaveEntry.IsPassword = true;
        BotonOjo.Text = "👁";

        LimpiarErrores();

        _entrando = false;
        _abriendoRegistro = false;

        SetCargando(false);

        Opacity = 1;

        await AnimarEntradaAsync();
    }

    // ==========================================
    // ANIMACIONES
    // ==========================================

    private async Task AnimarEntradaAsync()
    {
        VisualElement[] elementos =
        {
            LogoBorder,
            TituloStack,
            TarjetaLogin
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

    private async Task TemblarAsync()
    {
        foreach (double dx in new double[]
        {
            -10, 10, -8, 8, -4, 4, 0
        })
        {
            await TarjetaLogin.TranslateToAsync(
                dx, 0, 45);
        }
    }

    private void OnEntrarPressed(
        object? sender,
        EventArgs e)
    {
        _ = BotonEntrar.ScaleToAsync(
            0.96, 80, Easing.CubicOut);
    }

    private void OnEntrarReleased(
        object? sender,
        EventArgs e)
    {
        _ = BotonEntrar.ScaleToAsync(
            1, 120, Easing.CubicOut);
    }

    // ==========================================
    // CAMPOS
    // ==========================================

    private void OnCampoFocused(
        object? sender,
        FocusEventArgs e)
    {
        var borde = sender == UsuarioEntry
            ? BordeUsuario
            : BordeClave;

        borde.Stroke = BordeEnfocado;
    }

    private void OnCampoUnfocused(
        object? sender,
        FocusEventArgs e)
    {
        if (sender == UsuarioEntry)
        {
            BordeUsuario.Stroke =
                ErrorUsuarioLabel.IsVisible
                    ? BordeError
                    : BordeNormal;
        }
        else
        {
            BordeClave.Stroke =
                ErrorClaveLabel.IsVisible
                    ? BordeError
                    : BordeNormal;
        }
    }

    private void OnOjoClicked(
        object? sender,
        EventArgs e)
    {
        ClaveEntry.IsPassword =
            !ClaveEntry.IsPassword;

        BotonOjo.Text =
            ClaveEntry.IsPassword ? "👁" : "🙈";
    }

    // ==========================================
    // INICIAR SESIÓN CON SQLITE
    // ==========================================

    private async void OnEntrarClicked(
        object? sender,
        EventArgs e)
    {
        if (_entrando || _abriendoRegistro)
            return;

        LimpiarErrores();

        string usuario =
            UsuarioEntry.Text?.Trim() ?? "";

        string clave =
            ClaveEntry.Text ?? "";

        bool hayError = false;

        if (string.IsNullOrWhiteSpace(usuario))
        {
            MostrarErrorCampo(
                ErrorUsuarioLabel,
                BordeUsuario,
                "Escribe tu usuario o correo.");

            hayError = true;
        }

        if (string.IsNullOrWhiteSpace(clave))
        {
            MostrarErrorCampo(
                ErrorClaveLabel,
                BordeClave,
                "Escribe tu contraseña.");

            hayError = true;
        }

        if (hayError)
        {
            await TemblarAsync();
            return;
        }

        _entrando = true;
        SetCargando(true);

        try
        {
            var resultado =
                await _auth.IniciarSesionAsync(
                    usuario,
                    clave
                );

            if (!resultado.Exito)
            {
                MostrarError(resultado.Mensaje);

                ClaveEntry.Text = "";

                BordeUsuario.Stroke = BordeError;
                BordeClave.Stroke = BordeError;

                await TemblarAsync();

                return;
            }

            // Activar menú lateral
            Shell.Current.FlyoutBehavior =
                FlyoutBehavior.Flyout;

            ClaveEntry.Text = "";

            // Animación de salida
            await this.FadeToAsync(
               0, 250, Easing.CubicIn);

            // Entrar a la pantalla principal
            await Shell.Current.GoToAsync(
                "//Principal");
        }
        catch (Exception)
        {
            _auth.CerrarSesion();

            Opacity = 1;

            Shell.Current.FlyoutBehavior =
                FlyoutBehavior.Disabled;

            MostrarError(
                "No se pudo iniciar sesión. " +
                "Inténtalo nuevamente.");
        }
        finally
        {
            _entrando = false;
            SetCargando(false);
        }
    }

    // ==========================================
    // CREAR CUENTA
    // ==========================================

    private async void OnCrearCuentaClicked(
        object? sender,
        EventArgs e)
    {
        if (_entrando || _abriendoRegistro)
            return;

        _abriendoRegistro = true;

        BotonCrearCuenta.IsEnabled = false;
        BotonEntrar.IsEnabled = false;

        try
        {
            LimpiarErrores();

            ClaveEntry.Text = "";

            await Shell.Current.GoToAsync(
                "RegistroPage");
        }
        catch (Exception)
        {
            MostrarError(
                "No se pudo abrir el registro.");
        }
        finally
        {
            _abriendoRegistro = false;

            BotonCrearCuenta.IsEnabled = true;
            BotonEntrar.IsEnabled = true;
        }
    }

    // ==========================================
    // INDICADOR DE CARGA
    // ==========================================

    private void SetCargando(bool cargando)
    {
        Cargando.IsVisible = cargando;
        Cargando.IsRunning = cargando;

        BotonEntrar.Text =
            cargando ? "" : "Entrar";

        BotonEntrar.IsEnabled = !cargando;
        BotonCrearCuenta.IsEnabled = !cargando;

        UsuarioEntry.IsEnabled = !cargando;
        ClaveEntry.IsEnabled = !cargando;
        BotonOjo.IsEnabled = !cargando;
    }

    // ==========================================
    // MANEJO DE ERRORES
    // ==========================================

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }

    private static void MostrarErrorCampo(
        Label etiqueta,
        Border borde,
        string mensaje)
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
