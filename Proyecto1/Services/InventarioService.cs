using Proyecto1.Models;

namespace Proyecto1.Services;

public class ResultadoOperacion
{
    public bool Exito { get; init; }
    public string Mensaje { get; init; } = "";

    public static ResultadoOperacion Ok(string mensaje = "") =>
        new() { Exito = true, Mensaje = mensaje };

    public static ResultadoOperacion Error(string mensaje) =>
        new() { Exito = false, Mensaje = mensaje };
}

// Lógica de inventario. Trabaja sobre las colecciones de DatosObjetos.
public static class InventarioService
{
    // ---------- Validaciones (las usarán los ViewModels para los errores inline) ----------

    // Valida la cantidad al registrar un objeto. Devuelve el mensaje de error o null si es válida.
    public static string? ValidarCantidadObjeto(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return "La cantidad es obligatoria.";

        if (!int.TryParse(texto.Trim(), out int cantidad))
        {
            return decimal.TryParse(texto.Trim(), out _)
                ? "No se permiten cantidades decimales."
                : "La cantidad debe ser un número entero.";
        }

        if (cantidad < 0)
            return "La cantidad no puede ser negativa.";

        if (cantidad == 0)
            return "La cantidad debe ser mayor que cero.";

        return null;
    }

    // Valida la cantidad a prestar contra las existencias del objeto.
    public static string? ValidarCantidadPrestamo(ObjetoItem? objeto, string? texto)
    {
        if (objeto == null)
            return "Selecciona un objeto.";

        if (objeto.CantidadDisponible <= 0)
            return "Este objeto no tiene existencias disponibles.";

        if (string.IsNullOrWhiteSpace(texto))
            return "La cantidad a prestar es obligatoria.";

        if (!int.TryParse(texto.Trim(), out int cantidad))
        {
            return decimal.TryParse(texto.Trim(), out _)
                ? "No se permiten cantidades decimales."
                : "La cantidad debe ser un número entero.";
        }

        if (cantidad <= 0)
            return "La cantidad debe ser mayor que cero.";

        if (cantidad > objeto.CantidadDisponible)
        {
            return objeto.CantidadDisponible == 1
                ? "Solo tienes 1 unidad disponible de este objeto."
                : $"Solo tienes {objeto.CantidadDisponible} unidades disponibles de este objeto.";
        }

        return null;
    }

    // ---------- Operaciones ----------

    // Registra un objeto nuevo: al inicio todo el stock está disponible.
    public static ResultadoOperacion RegistrarObjeto(ObjetoItem objeto)
    {
        if (objeto.CantidadTotal <= 0)
            return ResultadoOperacion.Error("La cantidad debe ser mayor que cero.");

        objeto.CantidadDisponible = objeto.CantidadTotal;
        DatosObjetos.Objetos.Add(objeto);
        return ResultadoOperacion.Ok();
    }

    // Guarda el préstamo y descuenta del inventario. Si algo falla, no queda nada a medias.
    public static ResultadoOperacion Prestar(Prestamo prestamo)
    {
        // Siempre se trabaja con el objeto real de la lista, no con una copia
        var objeto = DatosObjetos.Objetos.FirstOrDefault(o => o.Id == prestamo.Objeto.Id);
        if (objeto == null)
            return ResultadoOperacion.Error("El objeto seleccionado ya no existe.");

        string? error = ValidarCantidadPrestamo(objeto, prestamo.CantidadPrestada.ToString());
        if (error != null)
            return ResultadoOperacion.Error(error);

        int disponibleAntes = objeto.CantidadDisponible;
        bool guardado = false;

        try
        {
            prestamo.Objeto = objeto;
            prestamo.Estado = "Prestado";
            prestamo.FechaDevolucion = null;

            DatosObjetos.Prestamos.Add(prestamo);
            guardado = true;

            objeto.CantidadDisponible = disponibleAntes - prestamo.CantidadPrestada;
            RefrescarObjeto(objeto);

            return ResultadoOperacion.Ok("Préstamo registrado.");
        }
        catch
        {
            // Deshacer: si falló, el inventario vuelve a como estaba
            objeto.CantidadDisponible = disponibleAntes;
            if (guardado)
                DatosObjetos.Prestamos.Remove(prestamo);

            return ResultadoOperacion.Error("No se pudo guardar el préstamo.");
        }
    }

    // Marca el préstamo como devuelto y suma las unidades, una sola vez.
    public static ResultadoOperacion Devolver(Prestamo prestamo)
    {
        if (prestamo.YaDevuelto)
            return ResultadoOperacion.Error("Este préstamo ya fue devuelto.");

        var objeto = DatosObjetos.Objetos.FirstOrDefault(o => o.Id == prestamo.Objeto.Id);
        if (objeto == null)
            return ResultadoOperacion.Error("El objeto de este préstamo ya no existe.");

        // Nunca supera el total
        objeto.CantidadDisponible = Math.Min(
            objeto.CantidadTotal,
            objeto.CantidadDisponible + prestamo.CantidadPrestada);

        prestamo.Estado = "Devuelto";
        prestamo.FechaDevolucion = DateTime.Today;

        RefrescarObjeto(objeto);
        RefrescarPrestamo(prestamo);

        return ResultadoOperacion.Ok("Objeto devuelto al inventario.");
    }

    // ---------- Refrescar listados ----------
    // Los modelos no avisan a la pantalla cuando cambian. Reasignar el elemento
    // en la ObservableCollection hace que el listado se redibuje.

    private static void RefrescarObjeto(ObjetoItem objeto)
    {
        int i = DatosObjetos.Objetos.IndexOf(objeto);
        if (i >= 0)
            DatosObjetos.Objetos[i] = objeto;
    }

    private static void RefrescarPrestamo(Prestamo prestamo)
    {
        int i = DatosObjetos.Prestamos.IndexOf(prestamo);
        if (i >= 0)
            DatosObjetos.Prestamos[i] = prestamo;
    }
}