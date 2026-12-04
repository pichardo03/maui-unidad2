
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;
using System.Text.RegularExpressions;
using SQLite;

namespace Proyecto1.ViewModels;

public partial class PersonaFormViewModel :
    ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    // ==========================================
    // MODO CREACIÓN O EDICIÓN
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Titulo))]
    [NotifyPropertyChangedFor(nameof(Subtitulo))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    private bool esEdicion;

    private Persona? personaEditando;

    public string Titulo =>
        EsEdicion ? "Editar persona" : "Nueva persona";

    public string Subtitulo => EsEdicion
        ? "Modifica los datos de la persona"
        : "Los campos con * son obligatorios";

    public string TextoBotonGuardar => EsEdicion
        ? "Guardar cambios"
        : "Guardar persona";

    public string NombreRegistro =>
        personaEditando?.Nombre ?? "";

    // ==========================================
    // ESTADO DE CARGA
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarPersonaCommand))]
    private bool estaGuardando;

    public bool PuedeGuardar => !EstaGuardando;

    // ==========================================
    // RECIBIR PERSONA PARA EDITAR
    // ==========================================

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Persona", out var valor)
            && valor is Persona persona)
        {
            CargarPersona(persona);
        }
    }

    private void CargarPersona(Persona persona)
    {
        personaEditando = persona;

        Nombre = persona.Nombre;
        Telefono = persona.Telefono;
        Correo = persona.Correo ?? "";

        EsEdicion = true;

        LimpiarErrores();
    }

    // ==========================================
    // DATOS DEL FORMULARIO
    // ==========================================

    [ObservableProperty]
    private string nombre = "";

    [ObservableProperty]
    private string telefono = "";

    [ObservableProperty]
    private string correo = "";

    // ==========================================
    // MENSAJES DE ERROR INLINE
    // ==========================================

    [ObservableProperty]
    private string errorNombre = "";

    [ObservableProperty]
    private string errorTelefono = "";

    [ObservableProperty]
    private string errorCorreo = "";

    // ==========================================
    // EVENTOS
    // ==========================================

    public event EventHandler<string>? PersonaGuardada;

    // ==========================================
    // LIMPIAR ERRORES AL ESCRIBIR
    // ==========================================

    partial void OnNombreChanged(string value)
    {
        ErrorNombre = "";
    }

    partial void OnTelefonoChanged(string value)
    {
        ErrorTelefono = "";
    }

    partial void OnCorreoChanged(string value)
    {
        ErrorCorreo = "";
    }

    // ==========================================
    // NORMALIZAR TELÉFONO
    // ==========================================

    private static string NormalizarTelefono(string valor)
    {
        return Regex.Replace(valor, @"[^0-9]", "");
    }

    // ==========================================
    // VALIDAR LOS CAMPOS
    // ==========================================

    private bool Validar()
    {
        LimpiarErrores();

        bool esValido = true;

        // VALIDAR NOMBRE

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            ErrorNombre = "El nombre es obligatorio.";
            esValido = false;
        }
        else if (Nombre.Trim().Length < 3)
        {
            ErrorNombre =
                "El nombre debe tener al menos 3 caracteres.";

            esValido = false;
        }

        // VALIDAR TELÉFONO

        if (string.IsNullOrWhiteSpace(Telefono))
        {
            ErrorTelefono =
                "El teléfono es obligatorio.";

            esValido = false;
        }
        else if (!Regex.IsMatch(
            Telefono.Trim(), @"^\+?[0-9\s()-]{7,20}$"))
        {
            ErrorTelefono =
                "Introduce un teléfono válido.";

            esValido = false;
        }
        else
        {
            string digitos =
                NormalizarTelefono(Telefono);

            if (digitos.Length < 7 ||
                digitos.Length > 15)
            {
                ErrorTelefono =
                    "El teléfono debe contener entre " +
                    "7 y 15 dígitos.";

                esValido = false;
            }
        }

        // VALIDAR CORREO (OPCIONAL)

        if (!string.IsNullOrWhiteSpace(Correo) &&
            !Regex.IsMatch(
                Correo.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ErrorCorreo =
                "Introduce un correo electrónico válido.";

            esValido = false;
        }

        return esValido;
    }

    // ==========================================
    // GUARDAR PERSONA EN SQLITE
    // ==========================================

    [RelayCommand(CanExecute = nameof(PuedeGuardar))]
    private async Task GuardarPersonaAsync()
    {
        if (EstaGuardando)
            return;

        if (!Validar())
            return;

        EstaGuardando = true;

        string nombreLimpio = Nombre.Trim();

        string telefonoLimpio =
            NormalizarTelefono(Telefono);

        string correoLimpio = Correo.Trim();

        try
        {
            await _database.InicializarAsync();

            // ==================================
            // COMPROBAR TELÉFONOS DUPLICADOS
            // ==================================

            var personas =
                await _database.ObtenerPersonasAsync();

            bool telefonoDuplicado = personas.Any(p =>
                NormalizarTelefono(p.Telefono)
                    == telefonoLimpio
                && p.Id != personaEditando?.Id);

            if (telefonoDuplicado)
            {
                ErrorTelefono =
                    "Ya existe una persona registrada " +
                    "con este número de teléfono.";

                return;
            }

            // ==================================
            // CREAR O ACTUALIZAR PERSONA
            // ==================================

            var persona = new Persona
            {
                Id = personaEditando?.Id
                    ?? Guid.NewGuid(),

                Nombre = nombreLimpio,

                Telefono = telefonoLimpio,

                Correo = correoLimpio
            };

            // GUARDAR EN SQLITE

            await _database.GuardarPersonaAsync(persona);

            if (EsEdicion)
            {
                personaEditando = persona;
            }
            else
            {
                LimpiarFormulario();
            }

            // NOTIFICAR GUARDADO EXITOSO

            PersonaGuardada?.Invoke(
                this,
                nombreLimpio);
        }
        catch (SQLiteException ex)
            when (((int)ex.Result & 0xFF) ==
                  (int)SQLite3.Result.Constraint)
        {
            ErrorTelefono =
                "El teléfono ya está registrado " +
                "o los datos incumplen una restricción.";
        }
        catch (InvalidOperationException ex)
        {
            ErrorNombre = ex.Message;
        }
        catch (Exception)
        {
            ErrorNombre =
                "No se pudo guardar la persona. " +
                "Inténtalo nuevamente.";
        }
        finally
        {
            EstaGuardando = false;
        }
    }

    // ==========================================
    // ELIMINAR PERSONA DE SQLITE
    // ==========================================

    public async Task<ResultadoOperacion> EliminarAsync()
    {
        if (personaEditando == null)
        {
            return ResultadoOperacion.Error(
                "No hay ninguna persona para eliminar.");
        }

        if (EstaGuardando)
        {
            return ResultadoOperacion.Error(
                "Hay una operación en curso.");
        }

        EstaGuardando = true;

        try
        {
            await _database.EliminarPersonaAsync(
                personaEditando.Id);

            return ResultadoOperacion.Ok(
                "Persona eliminada correctamente.");
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion.Error(
                ex.Message);
        }
        catch (Exception)
        {
            return ResultadoOperacion.Error(
                "No se pudo eliminar la persona.");
        }
        finally
        {
            EstaGuardando = false;
        }
    }

    // ==========================================
    // LIMPIAR FORMULARIO
    // ==========================================

    public void LimpiarFormulario()
    {
        personaEditando = null;

        EsEdicion = false;

        Nombre = "";
        Telefono = "";
        Correo = "";

        LimpiarErrores();
    }

    private void LimpiarErrores()
    {
        ErrorNombre = "";
        ErrorTelefono = "";
        ErrorCorreo = "";
    }

    // ==========================================
    // COMPATIBILIDAD TEMPORAL CON LA VISTA
    // ==========================================


}
