using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class FormularioPage : ContentPage
{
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
    // MOSTRAR IMAGEN
    // ==========================================
    private async Task MostrarImagen(FileResult foto)
    {
        Stream stream = await foto.OpenReadAsync();

        ImagenObjeto.Source =
            ImageSource.FromStream(() => stream);

        ImagenObjeto.IsVisible = true;
        SinImagen.IsVisible = false;
    }

    // ==========================================
    // GUARDAR COMO PRÉSTAMO
    // ==========================================
    private async void OnPrestamoClicked(object? sender, EventArgs e)
    {
        if (!ValidarFormulario())
            return;

        ObjetoItem nuevoObjeto = new ObjetoItem
        {
            Nombre = NombreObjeto.Text,
            Descripcion = DescripcionObjeto.Text,
            Tipo = "Prestamo"
        };

        DatosObjetos.Objetos.Add(nuevoObjeto);

        await DisplayAlertAsync(
            "Objeto agregado",
            $"{NombreObjeto.Text} fue agregado a Préstamos.",
            "Aceptar");

        await Shell.Current.GoToAsync("Lista?tipo=Prestamo");
    }

    // ==========================================
    // GUARDAR COMO INTERCAMBIO
    // ==========================================
    private async void OnIntercambioClicked(object? sender, EventArgs e)
    {
        if (!ValidarFormulario())
            return;

        ObjetoItem nuevoObjeto = new ObjetoItem
        {
            Nombre = NombreObjeto.Text,
            Descripcion = DescripcionObjeto.Text,
            Tipo = "Intercambio"
        };

        DatosObjetos.Objetos.Add(nuevoObjeto);

        await DisplayAlertAsync(
            "Objeto agregado",
            $"{NombreObjeto.Text} fue agregado a Intercambios.",
            "Aceptar");

        await Shell.Current.GoToAsync("Lista?tipo=Intercambio");
    }

    // ==========================================
    // VALIDAR FORMULARIO
    // ==========================================
    private bool ValidarFormulario()
    {
        if (string.IsNullOrWhiteSpace(NombreObjeto.Text))
        {
            DisplayAlertAsync(
                "Falta información",
                "Escribe el nombre del objeto.",
                "Aceptar");

            return false;
        }

        if (string.IsNullOrWhiteSpace(DescripcionObjeto.Text))
        {
            DisplayAlertAsync(
                "Falta información",
                "Escribe una descripción del objeto.",
                "Aceptar");

            return false;
        }

        return true;
    }
}