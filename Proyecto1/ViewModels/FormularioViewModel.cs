using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.ViewModels;

public partial class FormularioViewModel : ObservableObject
{
    // CAMPOS DEL FORMULARIO

    [ObservableProperty]
    private string nombreObjeto = "";

    [ObservableProperty]
    private string descripcionObjeto = "";

    // Se usa texto (no int) para poder detectar vacío, decimales y letras
    [ObservableProperty]
    private string cantidad = "";

    [ObservableProperty]
    private string? rutaImagen;

    // IMAGEN Y VISTA PREVIA

    [ObservableProperty]
    private ImageSource? imagenSeleccionada;

    [ObservableProperty]
    private bool tieneImagen;

    // MENSAJES INLINE

    [ObservableProperty]
    private string errorNombre = "";

    [ObservableProperty]
    private string errorDescripcion = "";

    [ObservableProperty]
    private string errorCantidad = "";

    [ObservableProperty]
    private string errorImagen = "";

    // EVENTOS PARA NOTIFICAR A LA VISTA

    public event EventHandler<string>? ObjetoGuardado;
    public event EventHandler<string>? AvisoSolicitado;

    // Al escribir en Cantidad, se quita el error anterior
    partial void OnCantidadChanged(string value)
    {
        if (!string.IsNullOrEmpty(ErrorCantidad))
            ErrorCantidad = "";
    }

    // VALIDAR TODOS LOS CAMPOS

    private bool Validar()
    {
        ErrorNombre = "";
        ErrorDescripcion = "";
        ErrorCantidad = "";
        ErrorImagen = "";

        bool esValido = true;

        if (string.IsNullOrWhiteSpace(NombreObjeto))
        {
            ErrorNombre = "Debes escribir el nombre del objeto.";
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

        // La cantidad se valida en el servicio de inventario
        string? errorCant =
            InventarioService.ValidarCantidadObjeto(Cantidad);

        if (errorCant != null)
        {
            ErrorCantidad = errorCant;
            esValido = false;
        }

        // La fotografía es opcional.
        // Por eso no mostramos error cuando no hay imagen.

        return esValido;
    }

    // TOMAR FOTO

    [RelayCommand]
    private async Task TomarFotoAsync()
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                AvisoSolicitado?.Invoke(
                    this,
                    "La cámara no está disponible en este dispositivo.");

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

    // SELECCIONAR IMAGEN DE LA GALERÍA

    [RelayCommand]
    private async Task AbrirGaleriaAsync()
    {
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
                "No se pudo seleccionar la imagen: " + ex.Message);
        }
    }

    // COPIAR LA IMAGEN AL ALMACENAMIENTO DE LA APP

    private async Task CargarImagenAsync(FileResult foto)
    {
        string destino = Path.Combine(
            FileSystem.AppDataDirectory,
            Guid.NewGuid().ToString("N") +
            Path.GetExtension(foto.FileName));

        using (Stream origen = await foto.OpenReadAsync())
        using (FileStream salida = File.Create(destino))
        {
            await origen.CopyToAsync(salida);
        }

        RutaImagen = destino;

        ImagenSeleccionada = ImageSource.FromFile(destino);

        TieneImagen = true;
        ErrorImagen = "";
    }

    // GUARDAR OBJETO

    [RelayCommand]
    private void GuardarObjeto()
    {
        if (!Validar())
            return;

        string nombre = NombreObjeto.Trim();

        var nuevo = new ObjetoItem
        {
            Nombre = nombre,
            Descripcion = DescripcionObjeto.Trim(),
            CantidadTotal = int.Parse(Cantidad.Trim()),
            RutaImagen = RutaImagen
        };

        // El servicio deja todo el stock como disponible y lo agrega a la lista
        var resultado = InventarioService.RegistrarObjeto(nuevo);

        if (!resultado.Exito)
        {
            ErrorCantidad = resultado.Mensaje;
            return;
        }

        // LIMPIAR EL FORMULARIO

        NombreObjeto = "";
        DescripcionObjeto = "";
        Cantidad = "";
        RutaImagen = null;
        ImagenSeleccionada = null;
        TieneImagen = false;

        ErrorNombre = "";
        ErrorDescripcion = "";
        ErrorCantidad = "";
        ErrorImagen = "";

        // NOTIFICAR GUARDADO EXITOSO

        ObjetoGuardado?.Invoke(this, nombre);
    }
}