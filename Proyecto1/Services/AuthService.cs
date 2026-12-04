
using System.Security.Cryptography;
using System.Net.Mail;
using Proyecto1.Models;
using SQLite;

namespace Proyecto1.Services;

public class AuthService
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    public static AuthService Instancia { get; } = new();

    private const int Iteraciones = 600_000;
    private const int TamanoSalt = 32;
    private const int TamanoHash = 32;

    // Usuario que tiene la sesión iniciada
    public Usuario? UsuarioActual { get; private set; }

    public bool SesionIniciada => UsuarioActual != null;

    // ==========================================
    // REGISTRAR NUEVO USUARIO
    // ==========================================

    public async Task<(bool Exito, string Mensaje, string Campo)>
        RegistrarAsync(
            string nombreCompleto,
            string nombreUsuario,
            string correo,
            string clave,
            string confirmarClave)
    {
        nombreCompleto = nombreCompleto.Trim();

        nombreUsuario = nombreUsuario
            .Trim()
            .ToLowerInvariant();

        correo = correo
            .Trim()
            .ToLowerInvariant();

        // Validar nombre
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            return (false,
                "Escribe tu nombre completo.",
                "Nombre");

        // Validar usuario
        if (nombreUsuario.Length < 3)
            return (false,
                "El usuario debe tener al menos 3 caracteres.",
                "Usuario");

        if (nombreUsuario.Any(char.IsWhiteSpace))
            return (false,
                "El usuario no puede contener espacios.",
                "Usuario");

        // Validar correo
        if (!CorreoValido(correo))
            return (false,
                "Escribe un correo electrónico válido.",
                "Correo");

        // Validar contraseña
        if (clave.Length < 8)
            return (false,
                "La contraseña debe tener al menos 8 caracteres.",
                "Clave");

        if (clave.Length > 128)
            return (false,
                "La contraseña es demasiado larga.",
                "Clave");

        if (clave != confirmarClave)
            return (false,
                "Las contraseñas no coinciden.",
                "ConfirmarClave");

        // Verificar registros duplicados
        if (await _database.ObtenerUsuarioAsync(
            nombreUsuario) != null)
        {
            return (false,
                "Este nombre de usuario ya está registrado.",
                "Usuario");
        }

        if (await _database.ObtenerUsuarioPorCorreoAsync(
            correo) != null)
        {
            return (false,
                "Este correo ya está registrado.",
                "Correo");
        }

        try
        {
            // Generar protección de la contraseña
            byte[] salt =
                RandomNumberGenerator.GetBytes(TamanoSalt);

            byte[] hash = await Task.Run(() =>
                GenerarHash(clave, salt));

            var usuario = new Usuario
            {
                NombreCompleto = nombreCompleto,
                NombreUsuario = nombreUsuario,
                Correo = correo,

                PasswordHash =
                    Convert.ToBase64String(hash),

                PasswordSalt =
                    Convert.ToBase64String(salt),

                FechaRegistro = DateTime.Now,
                Activo = true
            };

            await _database.RegistrarUsuarioAsync(usuario);

            return (true,
                "Cuenta creada correctamente.",
                "");
        }
        catch (SQLiteException ex)
            when (ex.Result == SQLite3.Result.Constraint)
        {
            // Protección adicional contra duplicados
            if (await _database.ObtenerUsuarioAsync(
                nombreUsuario) != null)
            {
                return (false,
                    "Este usuario ya está registrado.",
                    "Usuario");
            }

            if (await _database.ObtenerUsuarioPorCorreoAsync(
                correo) != null)
            {
                return (false,
                    "Este correo ya está registrado.",
                    "Correo");
            }

            return (false,
                "No se pudo registrar la cuenta.",
                "General");
        }
    }

    // ==========================================
    // INICIAR SESIÓN
    // ==========================================

    public async Task<(bool Exito, string Mensaje)>
        IniciarSesionAsync(
            string nombreUsuario,
            string clave)
    {
        UsuarioActual = null;

        nombreUsuario = nombreUsuario
            .Trim()
            .ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(nombreUsuario) ||
            string.IsNullOrWhiteSpace(clave))
        {
            return (false,
                "Completa todos los campos.");
        }

        if (clave.Length > 128)
            return (false,
                "Usuario o contraseña incorrectos.");

        Usuario? usuario;

        // Permite iniciar sesión con usuario o correo
        if (nombreUsuario.Contains('@'))
        {
            usuario = await _database
                .ObtenerUsuarioPorCorreoAsync(nombreUsuario);
        }
        else
        {
            usuario = await _database
                .ObtenerUsuarioAsync(nombreUsuario);
        }

        if (usuario == null || !usuario.Activo)
        {
            return (false,
                "Usuario o contraseña incorrectos.");
        }

        bool claveCorrecta = await Task.Run(() =>
            VerificarClave(
                clave,
                usuario.PasswordHash,
                usuario.PasswordSalt));

        if (!claveCorrecta)
        {
            return (false,
                "Usuario o contraseña incorrectos.");
        }

        UsuarioActual = usuario;

        return (true,
            $"Bienvenido, {usuario.NombreCompleto}.");
    }

    // ==========================================
    // CERRAR SESIÓN
    // ==========================================

    public void CerrarSesion()
    {
        UsuarioActual = null;
    }

    // ==========================================
    // SEGURIDAD DE CONTRASEÑAS
    // ==========================================

    private static byte[] GenerarHash(
        string clave,
        byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            clave,
            salt,
            Iteraciones,
            HashAlgorithmName.SHA256,
            TamanoHash
        );
    }

    private static bool VerificarClave(
        string clave,
        string hashGuardado,
        string saltGuardado)
    {
        try
        {
            byte[] salt =
                Convert.FromBase64String(saltGuardado);

            byte[] hashOriginal =
                Convert.FromBase64String(hashGuardado);

            byte[] hashIngresado =
                GenerarHash(clave, salt);

            return CryptographicOperations.FixedTimeEquals(
                hashOriginal,
                hashIngresado
            );
        }
        catch (FormatException)
        {
            return false;
        }
    }

    // ==========================================
    // VALIDACIÓN DE CORREO
    // ==========================================

    private static bool CorreoValido(string correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
            return false;

        return MailAddress.TryCreate(
            correo,
            out var direccion)
            && direccion.Address == correo;
    }
}
