
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Services;

namespace Proyecto1.ViewModels;

public partial class RegistroViewModel : ObservableObject
{
    private readonly AuthService _auth =
        AuthService.Instancia;

    // ==========================================
    // CAMPOS DEL FORMULARIO
    // ==========================================

    [ObservableProperty]
    private string nombreCompleto = "";

    [ObservableProperty]
    private string nombreUsuario = "";

    [ObservableProperty]
    private string correo = "";

    [ObservableProperty]
    private string clave = "";

    [ObservableProperty]
    private string confirmarClave = "";

    // ==========================================
    // ERRORES INLINE
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayErrorNombre))]
    private string errorNombre = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayErrorUsuario))]
    private string errorUsuario = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayErrorCorreo))]
    private string errorCorreo = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayErrorClave))]
    private string errorClave = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayErrorConfirmarClave))]
    private string errorConfirmarClave = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HayErrorGeneral))]
    private string errorGeneral = "";

    public bool HayErrorNombre =>
        !string.IsNullOrWhiteSpace(ErrorNombre);

    public bool HayErrorUsuario =>
        !string.IsNullOrWhiteSpace(ErrorUsuario);

    public bool HayErrorCorreo =>
        !string.IsNullOrWhiteSpace(ErrorCorreo);

    public bool HayErrorClave =>
        !string.IsNullOrWhiteSpace(ErrorClave);

    public bool HayErrorConfirmarClave =>
        !string.IsNullOrWhiteSpace(ErrorConfirmarClave);

    public bool HayErrorGeneral =>
        !string.IsNullOrWhiteSpace(ErrorGeneral);

    // ==========================================
    // ESTADO DE CARGA
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeRegistrar))]
    [NotifyCanExecuteChangedFor(nameof(RegistrarCommand))]
    [NotifyCanExecuteChangedFor(nameof(VolverCommand))]
    private bool estaCargando;

    public bool PuedeRegistrar => !EstaCargando;

    // ==========================================
    // MOSTRAR U OCULTAR CONTRASEÑAS
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconoClave))]
    private bool ocultarClave = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconoConfirmarClave))]
    private bool ocultarConfirmarClave = true;

    public string IconoClave =>
        OcultarClave ? "👁" : "🙈";

    public string IconoConfirmarClave =>
        OcultarConfirmarClave ? "👁" : "🙈";

    [RelayCommand]
    private void MostrarClave()
    {
        OcultarClave = !OcultarClave;
    }

    [RelayCommand]
    private void MostrarConfirmarClave()
    {
        OcultarConfirmarClave = !OcultarConfirmarClave;
    }

    // ==========================================
    // REGISTRAR CUENTA
    // ==========================================

    [RelayCommand(CanExecute = nameof(PuedeRegistrar))]
    private async Task RegistrarAsync()
    {
        if (EstaCargando)
            return;

        LimpiarErrores();

        if (!ValidarCampos())
            return;

        EstaCargando = true;

        try
        {
            var resultado = await _auth.RegistrarAsync(
                NombreCompleto,
                NombreUsuario,
                Correo,
                Clave,
                ConfirmarClave
            );

            if (!resultado.Exito)
            {
                switch (resultado.Campo)
                {
                    case "Nombre":
                        ErrorNombre = resultado.Mensaje;
                        break;

                    case "Usuario":
                        ErrorUsuario = resultado.Mensaje;
                        break;

                    case "Correo":
                        ErrorCorreo = resultado.Mensaje;
                        break;

                    case "Clave":
                        ErrorClave = resultado.Mensaje;
                        break;

                    case "ConfirmarClave":
                        ErrorConfirmarClave =
                            resultado.Mensaje;
                        break;

                    default:
                        ErrorGeneral = resultado.Mensaje;
                        break;
                }

                return;
            }

            // Iniciar sesión automáticamente
            var sesion = await _auth.IniciarSesionAsync(
                NombreUsuario,
                Clave
            );

            if (!sesion.Exito)
            {
                LimpiarFormulario();

                await Shell.Current.DisplayAlertAsync(
                    "Cuenta creada",
                    "Tu cuenta fue creada correctamente. " +
                    "Inicia sesión para continuar.",
                    "Aceptar"
                );

                await Shell.Current.GoToAsync("..");

                return;
            }

            // Limpiar los datos del formulario
            LimpiarFormulario();

            // Activar el menú lateral
            Shell.Current.FlyoutBehavior =
                FlyoutBehavior.Flyout;

            // Entrar directamente a la pantalla principal
            await Shell.Current.GoToAsync("//Principal");

        }
        catch (Exception)
        {
            ErrorGeneral =
                "No se pudo completar la operación. " +
                "Inténtalo nuevamente.";
        }
        finally
        {
            EstaCargando = false;
        }
    }

    // ==========================================
    // VALIDACIONES
    // ==========================================

    private bool ValidarCampos()
    {
        bool valido = true;

        if (string.IsNullOrWhiteSpace(NombreCompleto))
        {
            ErrorNombre = "Escribe tu nombre completo.";
            valido = false;
        }

        if (string.IsNullOrWhiteSpace(NombreUsuario))
        {
            ErrorUsuario = "Escribe un nombre de usuario.";
            valido = false;
        }
        else if (NombreUsuario.Trim().Length < 3)
        {
            ErrorUsuario =
                "El usuario debe tener al menos 3 caracteres.";

            valido = false;
        }
        else if (NombreUsuario.Contains('@') ||
                 NombreUsuario.Trim().Any(char.IsWhiteSpace))
        {
            ErrorUsuario =
                "El usuario no puede contener espacios ni @.";

            valido = false;
        }

        if (string.IsNullOrWhiteSpace(Correo))
        {
            ErrorCorreo = "Escribe tu correo electrónico.";
            valido = false;
        }

        if (string.IsNullOrWhiteSpace(Clave))
        {
            ErrorClave = "Escribe una contraseña.";
            valido = false;
        }
        else if (Clave.Length < 8)
        {
            ErrorClave =
                "La contraseña debe tener al menos 8 caracteres.";

            valido = false;
        }
        else if (Clave.Length > 128)
        {
            ErrorClave = "La contraseña es demasiado larga.";
            valido = false;
        }

        if (string.IsNullOrWhiteSpace(ConfirmarClave))
        {
            ErrorConfirmarClave =
                "Confirma tu contraseña.";

            valido = false;
        }
        else if (Clave != ConfirmarClave)
        {
            ErrorConfirmarClave =
                "Las contraseñas no coinciden.";

            valido = false;
        }

        return valido;
    }

    // ==========================================
    // LIMPIAR ERRORES AL ESCRIBIR
    // ==========================================

    partial void OnNombreCompletoChanged(string value)
    {
        ErrorNombre = "";
        ErrorGeneral = "";
    }

    partial void OnNombreUsuarioChanged(string value)
    {
        ErrorUsuario = "";
        ErrorGeneral = "";
    }

    partial void OnCorreoChanged(string value)
    {
        ErrorCorreo = "";
        ErrorGeneral = "";
    }

    partial void OnClaveChanged(string value)
    {
        ErrorClave = "";
        ErrorConfirmarClave = "";
        ErrorGeneral = "";
    }

    partial void OnConfirmarClaveChanged(string value)
    {
        ErrorConfirmarClave = "";
        ErrorGeneral = "";
    }

    // ==========================================
    // VOLVER AL LOGIN
    // ==========================================

    [RelayCommand(CanExecute = nameof(PuedeRegistrar))]
    private async Task VolverAsync()
    {
        if (EstaCargando)
            return;

        LimpiarFormulario();

        await Shell.Current.GoToAsync("..");
    }

    // ==========================================
    // LIMPIAR FORMULARIO
    // ==========================================

    public void LimpiarFormulario()
    {
        NombreCompleto = "";
        NombreUsuario = "";
        Correo = "";
        Clave = "";
        ConfirmarClave = "";

        OcultarClave = true;
        OcultarConfirmarClave = true;

        LimpiarErrores();
    }

    private void LimpiarErrores()
    {
        ErrorNombre = "";
        ErrorUsuario = "";
        ErrorCorreo = "";
        ErrorClave = "";
        ErrorConfirmarClave = "";
        ErrorGeneral = "";
    }
}
