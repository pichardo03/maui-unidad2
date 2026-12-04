
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;
using SQLite;

namespace Proyecto1.ViewModels;

public partial class FormularioViewModel :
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

    private ObjetoItem? objetoEditando;

    public string Titulo =>
        EsEdicion ? "Editar objeto" : "Nuevo objeto";

    public string Subtitulo => EsEdicion
        ? "Modifica la información del objeto"
        : "Agrega la información del objeto";

    public string TextoBotonGuardar => EsEdicion
        ? "Guardar cambios"
        : "Guardar objeto";

    public string NombreRegistro =>
        objetoEditando?.Nombre ?? "";

    // ==========================================
    // ESTADO DE CARGA
    // ==========================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PuedeGuardar))]
    [NotifyCanExecuteChangedFor(nameof(GuardarObjetoCommand))]
    private bool estaGuardando;

    public bool PuedeGuardar => !EstaGuardando;

    // ==========================================
    // RECIBIR OBJETO PARA EDITAR
    // ==========================================

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Objeto", out var valor)
            && valor is ObjetoItem objeto)
        {
            CargarObjeto(objeto);
        }
    }

    private void CargarObjeto(ObjetoItem objeto)
    {
        objetoEditando = objeto;

        NombreObjeto = objeto.Nombre;
        DescripcionObjeto = objeto.Descripcion;
        Cantidad = objeto.CantidadTotal.ToString();
        RutaImagen = objeto.RutaImagen;

        ImagenSeleccionada = null;
        TieneImagen = false;

        if (!string.IsNullOrWhiteSpace(objeto.RutaImagen)
            && File.Exists(objeto.RutaImagen))
        {
            ImagenSeleccionada =
                ImageSource.FromFile(objeto.RutaImagen);

            TieneImagen = true;
        }

        EsEdicion = true;

        LimpiarErrores();
    }

    // ==========================================
    // ELIMINAR OBJETO
    // ==========================================

    public async Task<ResultadoOperacion> EliminarAsync()
    {
        if (objetoEditando == null)
        {
            return ResultadoOperacion.Error(
                "No hay ningún objeto para eliminar.");
        }

        if (EstaGuardando)
        {
            return ResultadoOperacion.Error(
                "Hay una operación en curso.");
        }

        EstaGuardando = true;

        try
        {
            await _database.EliminarObjetoAsync(
                objetoEditando.Id);

            return ResultadoOperacionCorrecta();
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion.Error(ex.Message);
        }
        catch (Exception)
        {
            return ResultadoOperacion.Error(
                "No se pudo eliminar el objeto.");
        }
        finally
        {
            EstaGuardando = false;
        }
    }

    // ==========================================
    // CAMPOS DEL FORMULARIO
    // ==========================================

    [ObservableProperty]
    private string nombreObjeto = "";

    [ObservableProperty]
    private string descripcionObjeto = "";

    [ObservableProperty]
    private string cantidad = "";

    [ObservableProperty]
    private string? rutaImagen;

    // ==========================================
    // IMAGEN Y VISTA PREVIA
    // ==========================================

    [ObservableProperty]
    private ImageSource? imagenSeleccionada;

    [ObservableProperty]
    private bool tieneImagen;

    // ==========================================
    // ERRORES INLINE
    // ==========================================

    [ObservableProperty]
    private string errorNombre = "";

    [ObservableProperty]
    private string errorDescripcion = "";

    [ObservableProperty]
    private string errorCantidad = "";

    [ObservableProperty]
    private string errorImagen = "";

    // ==========================================
    // EVENTOS PARA NOTIFICAR A LA VISTA
    // ==========================================

    public event EventHandler<string>? ObjetoGuardado;

    public event EventHandler<string>? AvisoSolicitado;

    // ==========================================
    // LIMPIAR ERRORES AL ESCRIBIR
    // ==========================================

    partial void OnNombreObjetoChanged(string value)
    {
        ErrorNombre = "";
    }

    partial void OnDescripcionObjetoChanged(string value)
    {
        ErrorDescripcion = "";
    }

    partial void OnCantidadChanged(string value)
    {
        ErrorCantidad = "";
    }

    // ==========================================
    // VALIDACIONES
    // ==========================================

    private bool Validar()
    {
        LimpiarErrores();

        bool esValido = true;

        if (string.IsNullOrWhiteSpace(NombreObjeto))
        {
            ErrorNombre =
                "Debes escribir el nombre del objeto.";

            esValido = false;
        }
        else if (NombreObjeto.Trim().Length < 3)
        {
            ErrorNombre =
                "El nombre debe tener al menos 3 caracteres.";

            esValido = false;
        }

        if (string.IsNullOrWhiteSpace(DescripcionObjeto))
        {
            ErrorDescripcion =
                "Debes escribir una descripción del objeto.";

            esValido = false;
        }
        else if (DescripcionObjeto.Trim().Length < 10)
        {
            ErrorDescripcion =
                "La descripción debe tener al menos 10 caracteres.";

            esValido = false;
        }

        if (string.IsNullOrWhiteSpace(Cantidad))
        {
            ErrorCantidad =
                "Debes escribir la cantidad.";

            esValido = false;
        }
        else if (!int.TryParse(Cantidad.Trim(), out int unidades))
        {
            ErrorCantidad =
                "La cantidad debe ser un número entero.";

            esValido = false;
        }
        else if (unidades <= 0)
        {
            ErrorCantidad =
                "La cantidad debe ser mayor que cero.";

            esValido = false;
        }

        // La fotografía continúa siendo opcional.

        return esValido;
    }

    // ==========================================
    // TOMAR FOTO
    // ==========================================

    [RelayCommand]
    private async Task TomarFotoAsync()
    {
        if (EstaGuardando)
            return;

        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                AvisoSolicitado?.Invoke(
                    this,
                    "La cámara no está disponible " +
                    "en este dispositivo.");

                return;
            }

            FileResult? foto =
                await MediaPicker.Default.CapturePhotoAsync();

            if (foto != null)
            {
                await CargarImagenAsync(foto);
            }
        }
        catch (Exception ex)
        {
            AvisoSolicitado?.Invoke(
                this,
                "No se pudo tomar la foto: " + ex.Message);
        }
    }

    // ==========================================
    // SELECCIONAR IMAGEN
    // ==========================================

    [RelayCommand]
    private async Task AbrirGaleriaAsync()
    {
        if (EstaGuardando)
            return;

        try
        {
            var fotos =
                await MediaPicker.Default.PickPhotosAsync();

            FileResult? foto = fotos?.FirstOrDefault();

            if (foto != null)
            {
                await CargarImagenAsync(foto);
            }
        }
        catch (Exception ex)
        {
            AvisoSolicitado?.Invoke(
                this,
                "No se pudo seleccionar la imagen: " +
                ex.Message);
        }
    }

    // ==========================================
    // GUARDAR IMAGEN EN EL DISPOSITIVO
    // ==========================================

    private async Task CargarImagenAsync(FileResult foto)
    {
        string carpeta = Path.Combine(
            FileSystem.AppDataDirectory,
            "ImagenesObjetos");

        Directory.CreateDirectory(carpeta);

        string destino = Path.Combine(
            carpeta,
            Guid.NewGuid().ToString("N") +
            Path.GetExtension(foto.FileName));

        using (Stream origen = await foto.OpenReadAsync())
        using (FileStream salida = File.Create(destino))
        {
            await origen.CopyToAsync(salida);
        }

        RutaImagen = destino;

        ImagenSeleccionada =
            ImageSource.FromFile(destino);

        TieneImagen = true;
        ErrorImagen = "";
    }

    // ==========================================
    // GUARDAR OBJETO EN SQLITE
    // ==========================================

    [RelayCommand(CanExecute = nameof(PuedeGuardar))]
    private async Task GuardarObjetoAsync()
    {
        if (EstaGuardando)
            return;

        if (!Validar())
            return;

        EstaGuardando = true;

        string nombre = NombreObjeto.Trim();

        try
        {
            await _database.InicializarAsync();

            // Verificar nombres duplicados.
            // Ignora mayúsculas y minúsculas.

            var objetos =
                await _database.ObtenerObjetosAsync();

            bool nombreDuplicado = objetos.Any(x =>
                string.Equals(
                    x.Nombre.Trim(),
                    nombre,
                    StringComparison.OrdinalIgnoreCase)
                && x.Id != objetoEditando?.Id);

            if (nombreDuplicado)
            {
                ErrorNombre =
                    "Ya existe un objeto con este nombre.";

                return;
            }

            // Crear un objeto independiente para evitar
            // modificar el registro original si falla SQLite.

            var objeto = new ObjetoItem
            {
                Id = objetoEditando?.Id ?? Guid.NewGuid(),

                Nombre = nombre,

                Descripcion = DescripcionObjeto.Trim(),

                CantidadTotal = int.Parse(Cantidad.Trim()),

                CantidadDisponible =
                    objetoEditando?.CantidadDisponible ?? 0,

                RutaImagen = RutaImagen
            };

            // DatabaseService controla automáticamente
            // las cantidades disponibles y prestadas.

            await _database.GuardarObjetoAsync(objeto);

            if (EsEdicion)
            {
                objetoEditando = objeto;
            }
            else
            {
                LimpiarFormulario();
            }

            ObjetoGuardado?.Invoke(this, nombre);
        }
        catch (SQLiteException ex)
            when (ex.Result == SQLite3.Result.Constraint)
        {
            ErrorNombre =
                "Ya existe un objeto con este nombre " +
                "o los datos no cumplen las restricciones.";
        }
        catch (InvalidOperationException ex)
        {
            ErrorCantidad = ex.Message;
        }
        catch (Exception)
        {
            AvisoSolicitado?.Invoke(
                this,
                "No se pudo guardar el objeto. " +
                "Inténtalo nuevamente.");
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
        objetoEditando = null;

        EsEdicion = false;

        NombreObjeto = "";
        DescripcionObjeto = "";
        Cantidad = "";
        RutaImagen = null;

        ImagenSeleccionada = null;
        TieneImagen = false;

        LimpiarErrores();
    }

    private void LimpiarErrores()
    {
        ErrorNombre = "";
        ErrorDescripcion = "";
        ErrorCantidad = "";
        ErrorImagen = "";
    }

    // ==========================================
    // COMPATIBILIDAD TEMPORAL
    // ==========================================

    private ResultadoOperacion ResultadoOperacionCorrecta()
    {
        return ResultadoOperacion.Ok(
            "Objeto eliminado correctamente.");
    }

    // Método temporal para mantener la compatibilidad
    // con la página anterior hasta actualizarla.


}
