using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class FormularioPage : ContentPage
{
    // Ruta de la foto guardada dentro de la app (null si no se eligió foto)
    private string? rutaImagen;

    public FormularioPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // TOMAR FOTO
    // ==========================================
    private async void OnTomarFotoClicked(object? sender, EventArgs e)
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "La cámara no está disponible en este dispositivo.",
                    "Aceptar");

                return;
            }

            FileResult? foto =
                await MediaPicker.Default.CapturePhotoAsync();

            if (foto != null)
            {
                await MostrarImagen(foto);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo tomar la foto: " + ex.Message,
                "Aceptar");
        }
    }

    // ==========================================
    // SELECCIONAR FOTO DE LA GALERÍA
    // ==========================================
    private async void OnGaleriaClicked(object? sender, EventArgs e)
    {
        try
        {
            var fotos =
                await MediaPicker.Default.PickPhotosAsync();

            FileResult? foto = fotos?.FirstOrDefault();

            if (foto != null)
            {
                await MostrarImagen(foto);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo seleccionar la imagen: " + ex.Message,
                "Aceptar");
        }
    }

    // ==========================================
    // MOSTRAR Y GUARDAR LA IMAGEN
    // ==========================================
    private async Task MostrarImagen(FileResult foto)
    {
        // Se copia dentro de la carpeta de la app para poder usarla después
        string destino = Path.Combine(
            FileSystem.AppDataDirectory,
            Guid.NewGuid().ToString("N") + Path.GetExtension(foto.FileName));

        using (Stream origen = await foto.OpenReadAsync())
        using (FileStream salida = File.OpenWrite(destino))
        {
            await origen.CopyToAsync(salida);
        }

        rutaImagen = destino;

        ImagenObjeto.Source = ImageSource.FromFile(destino);
        ImagenObjeto.IsVisible = true;
        SinImagen.IsVisible = false;
    }

    // ==========================================
    // GUARDAR OBJETO
    // ==========================================
    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreObjeto.Text))
        {
            MostrarError("Escribe el nombre del objeto.");
            return;
        }

        if (string.IsNullOrWhiteSpace(DescripcionObjeto.Text))
        {
            MostrarError("Escribe una descripción del objeto.");
            return;
        }

        ErrorLabel.IsVisible = false;

        DatosObjetos.Objetos.Add(new ObjetoItem
        {
            Nombre = NombreObjeto.Text.Trim(),
            Descripcion = DescripcionObjeto.Text.Trim(),
            RutaImagen = rutaImagen
        });

        await DisplayAlertAsync(
            "Objeto agregado",
            $"{NombreObjeto.Text.Trim()} fue guardado correctamente.",
            "Aceptar");

        await Shell.Current.GoToAsync("..");
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
