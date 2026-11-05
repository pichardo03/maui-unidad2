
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
    private string errorImagen = "";

    // EVENTOS PARA NOTIFICAR A LA VISTA

    public event EventHandler<string>? ObjetoGuardado;
    public event EventHandler<string>? AvisoSolicitado;

    // VALIDAR TODOS LOS CAMPOS

    private bool Validar()
    {
        ErrorNombre = "";
        ErrorDescripcion = "";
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

        DatosObjetos.Objetos.Add(new ObjetoItem
        {
            Nombre = nombre,
            Descripcion = DescripcionObjeto.Trim(),
            RutaImagen = RutaImagen
        });

        // LIMPIAR EL FORMULARIO

        NombreObjeto = "";
        DescripcionObjeto = "";
        RutaImagen = null;
        ImagenSeleccionada = null;
        TieneImagen = false;

        ErrorNombre = "";
        ErrorDescripcion = "";
        ErrorImagen = "";

        // NOTIFICAR GUARDADO EXITOSO

        ObjetoGuardado?.Invoke(this, nombre);
    }
}
