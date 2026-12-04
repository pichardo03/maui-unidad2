
using SQLite;
using Proyecto1.Models;
using Microsoft.Maui.Storage;

namespace Proyecto1.Services;

public class DatabaseService
{
    private static SQLiteAsyncConnection? _database;

    private static readonly SemaphoreSlim _bloqueo = new(1, 1);

    public static DatabaseService Instancia { get; } = new();

    // ==========================================
    // INICIALIZACIÓN DE SQLITE
    // ==========================================

    public async Task InicializarAsync()
    {
        if (_database != null)
            return;

        await _bloqueo.WaitAsync();

        try
        {
            if (_database != null)
                return;

            string ruta = Path.Combine(
                FileSystem.AppDataDirectory,
                "ControlPrestamos.db3"
            );

            var conexion = new SQLiteAsyncConnection(
                ruta,
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.FullMutex
            );

            await conexion.CreateTableAsync<ObjetoItem>();
            await conexion.CreateTableAsync<Persona>();
            await conexion.CreateTableAsync<Prestamo>();
            await conexion.CreateTableAsync<Intercambio>();
            await conexion.CreateTableAsync<Usuario>();

            _database = conexion;
        }
        finally
        {
            _bloqueo.Release();
        }
    }

    private async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        await InicializarAsync();
        return _database!;
    }

    // ==========================================
    // OBJETOS
    // ==========================================

    public async Task<List<ObjetoItem>> ObtenerObjetosAsync()
    {
        var db = await ObtenerConexionAsync();

        return await db.Table<ObjetoItem>()
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task<ObjetoItem?> ObtenerObjetoAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        return await db.FindAsync<ObjetoItem>(id);
    }

    public async Task GuardarObjetoAsync(ObjetoItem objeto)
    {
        var db = await ObtenerConexionAsync();

        await db.RunInTransactionAsync(conexion =>
        {
            objeto.Nombre = objeto.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(objeto.Nombre))
                throw new InvalidOperationException(
                    "Escribe el nombre del objeto.");

            if (objeto.CantidadTotal <= 0)
                throw new InvalidOperationException(
                    "La cantidad debe ser mayor que cero.");

            var existente = conexion.Find<ObjetoItem>(objeto.Id);

            if (existente == null)
            {
                objeto.CantidadDisponible = objeto.CantidadTotal;

                conexion.Insert(objeto);
            }
            else
            {
                int prestadas =
                    existente.CantidadTotal -
                    existente.CantidadDisponible;

                if (objeto.CantidadTotal < prestadas)
                    throw new InvalidOperationException(
                        "La cantidad total no puede ser menor " +
                        "que las unidades prestadas.");

                objeto.CantidadDisponible =
                    objeto.CantidadTotal - prestadas;

                conexion.Update(objeto);
            }
        });
    }

    public async Task EliminarObjetoAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        await db.RunInTransactionAsync(conexion =>
        {
            bool tienePrestamos = conexion.Table<Prestamo>()
                .Where(x => x.ObjetoId == id)
                .Count() > 0;

            bool tieneIntercambios = conexion.Table<Intercambio>()
                .Where(x => x.ObjetoOfrecidoId == id)
                .Count() > 0;

            if (tienePrestamos || tieneIntercambios)
                throw new InvalidOperationException(
                    "No puedes eliminar un objeto que tiene " +
                    "préstamos o intercambios relacionados.");

            conexion.Delete<ObjetoItem>(id);
        });
    }

    // ==========================================
    // PERSONAS
    // ==========================================

    public async Task<List<Persona>> ObtenerPersonasAsync()
    {
        var db = await ObtenerConexionAsync();

        return await db.Table<Persona>()
            .OrderBy(x => x.Nombre)
            .ToListAsync();
    }

    public async Task<Persona?> ObtenerPersonaAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        return await db.FindAsync<Persona>(id);
    }

    public async Task GuardarPersonaAsync(Persona persona)
    {
        var db = await ObtenerConexionAsync();

        persona.Nombre = persona.Nombre.Trim();
        persona.Telefono = persona.Telefono.Trim();
        persona.Correo = persona.Correo.Trim();

        if (string.IsNullOrWhiteSpace(persona.Nombre))
            throw new InvalidOperationException(
                "Escribe el nombre de la persona.");

        if (string.IsNullOrWhiteSpace(persona.Telefono))
            throw new InvalidOperationException(
                "Escribe el teléfono de la persona.");

        await db.RunInTransactionAsync(conexion =>
        {
            var existente = conexion.Find<Persona>(persona.Id);

            if (existente == null)
                conexion.Insert(persona);
            else
                conexion.Update(persona);
        });
    }

    public async Task EliminarPersonaAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        await db.RunInTransactionAsync(conexion =>
        {
            bool tienePrestamos = conexion.Table<Prestamo>()
                .Where(x => x.PersonaId == id)
                .Count() > 0;

            bool tieneIntercambios = conexion.Table<Intercambio>()
                .Where(x => x.PersonaId == id)
                .Count() > 0;

            if (tienePrestamos || tieneIntercambios)
                throw new InvalidOperationException(
                    "Esta persona tiene registros relacionados.");

            conexion.Delete<Persona>(id);
        });
    }

    // ==========================================
    // PRÉSTAMOS
    // ==========================================

    public async Task<List<Prestamo>> ObtenerPrestamosAsync()
    {
        var db = await ObtenerConexionAsync();

        var prestamos = await db.Table<Prestamo>()
            .OrderByDescending(x => x.FechaPrestamo)
            .ToListAsync();

        foreach (var prestamo in prestamos)
        {
            prestamo.Objeto =
                await db.FindAsync<ObjetoItem>(prestamo.ObjetoId)
                ?? new ObjetoItem();

            prestamo.Persona =
                await db.FindAsync<Persona>(prestamo.PersonaId)
                ?? new Persona();
        }

        return prestamos;
    }

    public async Task GuardarPrestamoAsync(Prestamo prestamo)
    {
        var db = await ObtenerConexionAsync();

        await db.RunInTransactionAsync(conexion =>
        {
            prestamo.ObjetoId = prestamo.Objeto.Id;
            prestamo.PersonaId = prestamo.Persona.Id;

            if (prestamo.CantidadPrestada <= 0)
                throw new InvalidOperationException(
                    "La cantidad debe ser mayor que cero.");

            if (prestamo.FechaLimite.Date <
                prestamo.FechaPrestamo.Date)
                throw new InvalidOperationException(
                    "La fecha límite no puede ser anterior " +
                    "a la fecha del préstamo.");

            var persona = conexion.Find<Persona>(
                prestamo.PersonaId);

            if (persona == null)
                throw new InvalidOperationException(
                    "La persona seleccionada no existe.");

            var anterior = conexion.Find<Prestamo>(prestamo.Id);

            // Si estamos editando, recuperamos primero
            // las unidades del préstamo anterior.
            if (anterior != null)
            {
                if (anterior.YaDevuelto)
                    throw new InvalidOperationException(
                        "No se puede modificar un préstamo devuelto.");

                var objetoAnterior = conexion.Find<ObjetoItem>(
                    anterior.ObjetoId);

                if (objetoAnterior == null)
                    throw new InvalidOperationException(
                        "No se encontró el objeto anterior.");

                objetoAnterior.CantidadDisponible +=
                    anterior.CantidadPrestada;

                if (objetoAnterior.CantidadDisponible >
                    objetoAnterior.CantidadTotal)
                    throw new InvalidOperationException(
                        "Se detectó una inconsistencia de inventario.");

                conexion.Update(objetoAnterior);
            }

            var objeto = conexion.Find<ObjetoItem>(
                prestamo.ObjetoId);

            if (objeto == null)
                throw new InvalidOperationException(
                    "El objeto seleccionado no existe.");

            if (prestamo.CantidadPrestada >
                objeto.CantidadDisponible)
                throw new InvalidOperationException(
                    $"Solo hay {objeto.CantidadDisponible} " +
                    "unidades disponibles.");

            objeto.CantidadDisponible -=
                prestamo.CantidadPrestada;

            prestamo.Estado = "Prestado";
            prestamo.FechaDevolucion = null;

            conexion.Update(objeto);

            if (anterior == null)
                conexion.Insert(prestamo);
            else
                conexion.Update(prestamo);
        });
    }

    // ==========================================
    // DEVOLUCIÓN DE PRÉSTAMOS
    // ==========================================

    public async Task DevolverPrestamoAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        await db.RunInTransactionAsync(conexion =>
        {
            var prestamo = conexion.Find<Prestamo>(id);

            if (prestamo == null)
                throw new InvalidOperationException(
                    "El préstamo no existe.");

            // Evita devoluciones duplicadas
            if (prestamo.YaDevuelto)
                return;

            var objeto = conexion.Find<ObjetoItem>(
                prestamo.ObjetoId);

            if (objeto == null)
                throw new InvalidOperationException(
                    "No se encontró el objeto.");

            int nuevaCantidad =
                objeto.CantidadDisponible +
                prestamo.CantidadPrestada;

            if (nuevaCantidad > objeto.CantidadTotal)
                throw new InvalidOperationException(
                    "Se detectó una inconsistencia de inventario.");

            objeto.CantidadDisponible = nuevaCantidad;

            prestamo.Estado = "Devuelto";
            prestamo.FechaDevolucion = DateTime.Now;

            conexion.Update(objeto);
            conexion.Update(prestamo);
        });
    }

    public async Task EliminarPrestamoAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        await db.RunInTransactionAsync(conexion =>
        {
            var prestamo = conexion.Find<Prestamo>(id);

            if (prestamo == null)
                return;

            // Si todavía está prestado, recuperamos las unidades.
            if (!prestamo.YaDevuelto)
            {
                var objeto = conexion.Find<ObjetoItem>(
                    prestamo.ObjetoId);

                if (objeto == null)
                    throw new InvalidOperationException(
                        "No se encontró el objeto.");

                int nuevaCantidad =
                    objeto.CantidadDisponible +
                    prestamo.CantidadPrestada;

                if (nuevaCantidad > objeto.CantidadTotal)
                    throw new InvalidOperationException(
                        "Se detectó una inconsistencia de inventario.");

                objeto.CantidadDisponible = nuevaCantidad;

                conexion.Update(objeto);
            }

            conexion.Delete(prestamo);
        });
    }

    // ==========================================
    // INTERCAMBIOS
    // ==========================================

    public async Task<List<Intercambio>> ObtenerIntercambiosAsync()
    {
        var db = await ObtenerConexionAsync();

        var intercambios = await db.Table<Intercambio>()
            .OrderByDescending(x => x.Fecha)
            .ToListAsync();

        foreach (var intercambio in intercambios)
        {
            intercambio.ObjetoOfrecido =
                await db.FindAsync<ObjetoItem>(
                    intercambio.ObjetoOfrecidoId)
                ?? new ObjetoItem();

            intercambio.Persona =
                await db.FindAsync<Persona>(
                    intercambio.PersonaId)
                ?? new Persona();
        }

        return intercambios;
    }

    public async Task GuardarIntercambioAsync(
        Intercambio intercambio)
    {
        var db = await ObtenerConexionAsync();

        intercambio.ObjetoOfrecidoId =
            intercambio.ObjetoOfrecido.Id;

        intercambio.PersonaId =
            intercambio.Persona.Id;

        intercambio.ObjetoRecibido =
            intercambio.ObjetoRecibido.Trim();

        if (string.IsNullOrWhiteSpace(
            intercambio.ObjetoRecibido))
            throw new InvalidOperationException(
                "Escribe el objeto recibido.");

        await db.RunInTransactionAsync(conexion =>
        {
            if (conexion.Find<ObjetoItem>(
                intercambio.ObjetoOfrecidoId) == null)
                throw new InvalidOperationException(
                    "El objeto seleccionado no existe.");

            if (conexion.Find<Persona>(
                intercambio.PersonaId) == null)
                throw new InvalidOperationException(
                    "La persona seleccionada no existe.");

            var existente = conexion.Find<Intercambio>(
                intercambio.Id);

            if (existente == null)
                conexion.Insert(intercambio);
            else
                conexion.Update(intercambio);
        });
    }

    public async Task EliminarIntercambioAsync(Guid id)
    {
        var db = await ObtenerConexionAsync();

        await db.DeleteAsync<Intercambio>(id);
    }

    // ==========================================
    // USUARIOS Y CUENTAS
    // ==========================================

    public async Task<Usuario?> ObtenerUsuarioAsync(
        string nombreUsuario)
    {
        var db = await ObtenerConexionAsync();

        nombreUsuario = nombreUsuario.Trim().ToLowerInvariant();

        return await db.Table<Usuario>()
            .Where(x => x.NombreUsuario == nombreUsuario)
            .FirstOrDefaultAsync();
    }

    public async Task<Usuario?> ObtenerUsuarioPorCorreoAsync(
        string correo)
    {
        var db = await ObtenerConexionAsync();

        correo = correo.Trim().ToLowerInvariant();

        return await db.Table<Usuario>()
            .Where(x => x.Correo == correo)
            .FirstOrDefaultAsync();
    }

    public async Task RegistrarUsuarioAsync(Usuario usuario)
    {
        var db = await ObtenerConexionAsync();

        usuario.NombreCompleto =
            usuario.NombreCompleto.Trim();

        usuario.NombreUsuario =
            usuario.NombreUsuario.Trim().ToLowerInvariant();

        usuario.Correo =
            usuario.Correo.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(usuario.NombreCompleto) ||
            string.IsNullOrWhiteSpace(usuario.NombreUsuario) ||
            string.IsNullOrWhiteSpace(usuario.Correo) ||
            string.IsNullOrWhiteSpace(usuario.PasswordHash) ||
            string.IsNullOrWhiteSpace(usuario.PasswordSalt))
        {
            throw new InvalidOperationException(
                "Los datos de la cuenta están incompletos.");
        }

        await db.InsertAsync(usuario);
    }
}
