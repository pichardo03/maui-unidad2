
using Proyecto1.Models;
using Proyecto1.Services;

namespace Proyecto1.Views;

public partial class PrestamosPage : ContentPage
{
    private readonly DatabaseService _database =
        DatabaseService.Instancia;

    private bool cargando = false;
    private bool eliminando = false;
    private bool devolviendo = false;
    private bool navegando = false;

    public PrestamosPage()
    {
        InitializeComponent();
    }

    // ==========================================
    // CARGAR PRÉSTAMOS AL MOSTRAR LA PÁGINA
    // ==========================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarPrestamosAsync();
    }

    // ==========================================
    // OBTENER PRÉSTAMOS DESDE SQLITE
    // ==========================================

    private async Task CargarPrestamosAsync()
    {
        if (cargando)
            return;

        cargando = true;

        try
        {
            // INICIALIZACIÓN DIFERIDA DE SQLITE

            await _database.InicializarAsync();

            // OBTENER PRÉSTAMOS REGISTRADOS

            var prestamos =
                await _database.ObtenerPrestamosAsync();

            // MOSTRAR PRIMERO LOS PRÉSTAMOS ACTIVOS
            // Y DESPUÉS LOS DEVUELTOS

            ListaPrestamos.ItemsSource = prestamos
                .OrderBy(x => x.YaDevuelto)
                .ThenByDescending(x => x.FechaPrestamo)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudieron cargar los préstamos: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            cargando = false;
        }
    }

    // ==========================================
    // REGISTRAR NUEVO PRÉSTAMO
    // ==========================================

    private async void OnNuevoClicked(
        object? sender, EventArgs e)
    {
        if (navegando ||
            eliminando ||
            devolviendo ||
            cargando)
        {
            return;
        }

        navegando = true;

        try
        {
            await Shell.Current.GoToAsync(
                "PrestamoForm");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir el formulario: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // EDITAR PRÉSTAMO EXISTENTE
    // ==========================================

    private async void OnPrestamoTapped(
        object? sender, TappedEventArgs e)
    {
        if (navegando ||
            eliminando ||
            devolviendo ||
            cargando)
        {
            return;
        }

        if (sender is not BindableObject vista ||
            vista.BindingContext is not Prestamo prestamo)
        {
            return;
        }

        navegando = true;

        try
        {
            // OBTENER INFORMACIÓN ACTUALIZADA

            var prestamos =
                await _database.ObtenerPrestamosAsync();

            var prestamoActualizado = prestamos
                .FirstOrDefault(x => x.Id == prestamo.Id);

            if (prestamoActualizado == null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "Este préstamo ya no existe.",
                    "Aceptar");

                await CargarPrestamosAsync();

                return;
            }

            // ABRIR FORMULARIO EN MODO EDICIÓN

            await Shell.Current.GoToAsync(
                "PrestamoForm",
                new ShellNavigationQueryParameters
                {
                    { "Prestamo", prestamoActualizado }
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo abrir el préstamo: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            navegando = false;
        }
    }

    // ==========================================
    // ELIMINAR PRÉSTAMO DESDE SQLITE
    // ==========================================

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (eliminando ||
            devolviendo ||
            navegando ||
            cargando)
        {
            return;
        }

        if (sender is not Button boton ||
            boton.BindingContext is not Prestamo prestamo)
        {
            return;
        }

        eliminando = true;

        try
        {
            string detalle = prestamo.YaDevuelto
                ? ""
                : "\n\nLas unidades prestadas volverán al inventario.";

            // SOLICITAR CONFIRMACIÓN

            bool confirmar = await DisplayAlertAsync(
                "Eliminar préstamo",

                $"¿Seguro que deseas eliminar el préstamo " +
                $"de {prestamo.NombreObjeto} a " +
                $"{prestamo.NombrePersona}?" +
                detalle +
                "\n\nEsta acción no se puede deshacer.",

                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            // ELIMINAR PRÉSTAMO
            // SQLITE RECUPERA EL INVENTARIO SI ESTÁ ACTIVO

            await _database.EliminarPrestamoAsync(
                prestamo.Id);

            // ACTUALIZAR LISTADO

            await CargarPrestamosAsync();

            await DisplayAlertAsync(
                "Préstamo eliminado",
                "El préstamo fue eliminado correctamente.",
                "Aceptar");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "No se pudo eliminar",
                ex.Message,
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo eliminar el préstamo: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            eliminando = false;
        }
    }

    // ==========================================
    // REGISTRAR DEVOLUCIÓN
    // ==========================================

    private async void OnDevolverClicked(
        object? sender, EventArgs e)
    {
        if (devolviendo ||
            eliminando ||
            navegando ||
            cargando)
        {
            return;
        }

        if (sender is not Button boton ||
            boton.BindingContext is not Prestamo prestamo)
        {
            return;
        }

        // EVITAR DEVOLUCIONES DUPLICADAS

        if (prestamo.YaDevuelto)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Este préstamo ya fue devuelto.",
                "Aceptar");

            return;
        }

        devolviendo = true;
        boton.IsEnabled = false;

        bool devolucionRegistrada = false;

        try
        {
            // CONFIRMAR DEVOLUCIÓN

            bool confirmar = await DisplayAlertAsync(
                "Devolver préstamo",

                $"¿Confirmas que {prestamo.NombrePersona} " +
                $"devolvió {prestamo.CantidadPrestada} " +
                $"unidad(es) de {prestamo.NombreObjeto}?\n\n" +
                "Las unidades regresarán automáticamente " +
                "al inventario.",

                "Confirmar",
                "Cancelar");

            if (!confirmar)
                return;

            // REGISTRAR DEVOLUCIÓN EN SQLITE
            // Y RECUPERAR LAS UNIDADES

            await _database.DevolverPrestamoAsync(
                prestamo.Id);

            devolucionRegistrada = true;

            // ACTUALIZAR LISTADO

            await CargarPrestamosAsync();

            // MOSTRAR CONFIRMACIÓN

            await DisplayAlertAsync(
                "Devolución exitosa",

                $"Se registró la devolución de " +
                $"{prestamo.CantidadPrestada} unidad(es) " +
                $"de {prestamo.NombreObjeto}.\n\n" +
                "El inventario fue actualizado correctamente.",

                "Aceptar");
        }
        catch (InvalidOperationException ex)
        {
            await DisplayAlertAsync(
                "No se pudo devolver",
                ex.Message,
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                "No se pudo registrar la devolución: " +
                ex.Message,
                "Aceptar");
        }
        finally
        {
            devolviendo = false;

            // REACTIVAR EL BOTÓN SI NO SE COMPLETÓ
            // LA DEVOLUCIÓN

            if (!devolucionRegistrada)
            {
                boton.IsEnabled = true;
            }
        }
    }
}
