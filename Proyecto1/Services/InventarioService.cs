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
    // cantidadYaReservada: al EDITAR un préstamo, las unidades que ese mismo préstamo
    // ya tiene apartadas (se pueden volver a usar). Al crear uno nuevo es 0.
    public static string? ValidarCantidadPrestamo(ObjetoItem? objeto, string? texto, int cantidadYaReservada = 0)
    {
        if (objeto == null)
            return "Selecciona un objeto.";

        int disponible = objeto.CantidadDisponible + cantidadYaReservada;

        if (disponible <= 0)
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

        if (cantidad > disponible)
        {
            return disponible == 1
                ? "Solo tienes 1 unidad disponible de este objeto."
                : $"Solo tienes {disponible} unidades disponibles de este objeto.";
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

    // ---------- Editar ----------

    // Actualiza un objeto. El total nunca puede quedar por debajo de lo que está prestado.
    public static ResultadoOperacion ActualizarObjeto(
        ObjetoItem objeto, string nombre, string descripcion, int cantidadTotal, string? rutaImagen)
    {
        var real = DatosObjetos.Objetos.FirstOrDefault(o => o.Id == objeto.Id);
        if (real == null)
            return ResultadoOperacion.Error("El objeto ya no existe.");

        int prestadas = real.CantidadPrestada;
        if (cantidadTotal < prestadas)
        {
            return ResultadoOperacion.Error(prestadas == 1
                ? "Hay 1 unidad prestada, así que la cantidad no puede ser menor que 1."
                : $"Hay {prestadas} unidades prestadas, así que la cantidad no puede ser menor que {prestadas}.");
        }

        real.Nombre = nombre;
        real.Descripcion = descripcion;
        real.RutaImagen = rutaImagen;
        real.CantidadTotal = cantidadTotal;
        // Lo prestado no cambia: solo se ajusta lo que queda disponible
        real.CantidadDisponible = cantidadTotal - prestadas;

        RefrescarObjeto(real);
        RefrescarRelacionadosDeObjeto(real);

        return ResultadoOperacion.Ok("Objeto actualizado.");
    }

    // Actualiza una persona (se modifica el mismo objeto, así los préstamos la siguen viendo).
    public static ResultadoOperacion ActualizarPersona(
        Persona persona, string nombre, string telefono, string correo)
    {
        if (!DatosObjetos.Personas.Contains(persona))
            return ResultadoOperacion.Error("La persona ya no existe.");

        persona.Nombre = nombre;
        persona.Telefono = telefono;
        persona.Correo = correo;

        RefrescarPersona(persona);
        RefrescarRelacionadosDePersona(persona);

        return ResultadoOperacion.Ok("Persona actualizada.");
    }

    // Actualiza un préstamo. Si ya fue devuelto, el objeto y la cantidad no se tocan
    // (el inventario ya se repuso); solo cambian la persona y las fechas.
    public static ResultadoOperacion ActualizarPrestamo(
        Prestamo prestamo, ObjetoItem? objeto, int cantidad,
        Persona persona, DateTime fechaPrestamo, DateTime fechaLimite)
    {
        if (!DatosObjetos.Prestamos.Contains(prestamo))
            return ResultadoOperacion.Error("El préstamo ya no existe.");

        if (!prestamo.YaDevuelto)
        {
            var nuevo = objeto == null
                ? null
                : DatosObjetos.Objetos.FirstOrDefault(o => o.Id == objeto.Id);

            if (nuevo == null)
                return ResultadoOperacion.Error("El objeto seleccionado ya no existe.");

            var anterior = DatosObjetos.Objetos.FirstOrDefault(o => o.Id == prestamo.Objeto.Id);

            // Si sigue siendo el mismo objeto, las unidades de este préstamo cuentan como libres
            int reservadas = anterior != null && anterior.Id == nuevo.Id
                ? prestamo.CantidadPrestada
                : 0;

            string? error = ValidarCantidadPrestamo(nuevo, cantidad.ToString(), reservadas);
            if (error != null)
                return ResultadoOperacion.Error(error);

            // Primero se devuelven las unidades al objeto anterior, luego se descuentan del nuevo
            if (anterior != null)
            {
                anterior.CantidadDisponible = Math.Min(
                    anterior.CantidadTotal,
                    anterior.CantidadDisponible + prestamo.CantidadPrestada);
            }

            nuevo.CantidadDisponible -= cantidad;

            prestamo.Objeto = nuevo;
            prestamo.CantidadPrestada = cantidad;

            if (anterior != null && anterior != nuevo)
                RefrescarObjeto(anterior);
            RefrescarObjeto(nuevo);
        }

        prestamo.Persona = persona;
        prestamo.FechaPrestamo = fechaPrestamo;
        prestamo.FechaLimite = fechaLimite;

        RefrescarPrestamo(prestamo);

        return ResultadoOperacion.Ok("Préstamo actualizado.");
    }

    // Actualiza un intercambio (no afecta el inventario).
    public static ResultadoOperacion ActualizarIntercambio(
        Intercambio intercambio, ObjetoItem objetoOfrecido, string objetoRecibido,
        Persona persona, DateTime fecha)
    {
        if (!DatosObjetos.Intercambios.Contains(intercambio))
            return ResultadoOperacion.Error("El intercambio ya no existe.");

        intercambio.ObjetoOfrecido = objetoOfrecido;
        intercambio.ObjetoRecibido = objetoRecibido;
        intercambio.Persona = persona;
        intercambio.Fecha = fecha;

        RefrescarIntercambio(intercambio);

        return ResultadoOperacion.Ok("Intercambio actualizado.");
    }

    // ---------- Eliminar ----------

    // No se puede borrar un objeto con préstamos sin devolver: esos préstamos
    // quedarían sin objeto y ya no se podrían devolver.
    public static ResultadoOperacion EliminarObjeto(ObjetoItem objeto)
    {
        var real = DatosObjetos.Objetos.FirstOrDefault(o => o.Id == objeto.Id);
        if (real == null)
            return ResultadoOperacion.Error("El objeto ya no existe.");

        bool tienePrestamosActivos = DatosObjetos.Prestamos
            .Any(p => p.Objeto.Id == real.Id && !p.YaDevuelto);

        if (tienePrestamosActivos)
            return ResultadoOperacion.Error(
                "Este objeto tiene préstamos sin devolver. Devuélvelos antes de eliminarlo.");

        DatosObjetos.Objetos.Remove(real);
        return ResultadoOperacion.Ok("Objeto eliminado.");
    }

    // Igual que con los objetos: no se borra una persona con préstamos sin devolver.
    public static ResultadoOperacion EliminarPersona(Persona persona)
    {
        if (!DatosObjetos.Personas.Contains(persona))
            return ResultadoOperacion.Error("La persona ya no existe.");

        bool tienePrestamosActivos = DatosObjetos.Prestamos
            .Any(p => p.Persona == persona && !p.YaDevuelto);

        if (tienePrestamosActivos)
            return ResultadoOperacion.Error(
                "Esta persona tiene préstamos sin devolver. Regístralos como devueltos antes de eliminarla.");

        DatosObjetos.Personas.Remove(persona);
        return ResultadoOperacion.Ok("Persona eliminada.");
    }

    // Si el préstamo seguía activo, las unidades vuelven al inventario.
    public static ResultadoOperacion EliminarPrestamo(Prestamo prestamo)
    {
        if (!DatosObjetos.Prestamos.Contains(prestamo))
            return ResultadoOperacion.Error("El préstamo ya no existe.");

        ObjetoItem? objeto = null;

        if (!prestamo.YaDevuelto)
        {
            objeto = DatosObjetos.Objetos.FirstOrDefault(o => o.Id == prestamo.Objeto.Id);
            if (objeto != null)
            {
                objeto.CantidadDisponible = Math.Min(
                    objeto.CantidadTotal,
                    objeto.CantidadDisponible + prestamo.CantidadPrestada);
            }
        }

        DatosObjetos.Prestamos.Remove(prestamo);

        if (objeto != null)
            RefrescarObjeto(objeto);

        return ResultadoOperacion.Ok("Préstamo eliminado.");
    }

    public static ResultadoOperacion EliminarIntercambio(Intercambio intercambio)
    {
        if (!DatosObjetos.Intercambios.Remove(intercambio))
            return ResultadoOperacion.Error("El intercambio ya no existe.");

        return ResultadoOperacion.Ok("Intercambio eliminado.");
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

    private static void RefrescarPersona(Persona persona)
    {
        int i = DatosObjetos.Personas.IndexOf(persona);
        if (i >= 0)
            DatosObjetos.Personas[i] = persona;
    }

    private static void RefrescarIntercambio(Intercambio intercambio)
    {
        int i = DatosObjetos.Intercambios.IndexOf(intercambio);
        if (i >= 0)
            DatosObjetos.Intercambios[i] = intercambio;
    }

    // Si cambia el nombre de un objeto, los préstamos e intercambios que lo muestran
    // también se redibujan. (.ToList() = copia, porque no se puede recorrer una
    // colección mientras se reemplazan sus elementos.)
    private static void RefrescarRelacionadosDeObjeto(ObjetoItem objeto)
    {
        foreach (var p in DatosObjetos.Prestamos.Where(p => p.Objeto == objeto).ToList())
            RefrescarPrestamo(p);

        foreach (var x in DatosObjetos.Intercambios.Where(x => x.ObjetoOfrecido == objeto).ToList())
            RefrescarIntercambio(x);
    }

    private static void RefrescarRelacionadosDePersona(Persona persona)
    {
        foreach (var p in DatosObjetos.Prestamos.Where(p => p.Persona == persona).ToList())
            RefrescarPrestamo(p);

        foreach (var x in DatosObjetos.Intercambios.Where(x => x.Persona == persona).ToList())
            RefrescarIntercambio(x);
    }
}