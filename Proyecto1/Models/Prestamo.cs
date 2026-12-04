
using Microsoft.Maui.Graphics;
using SQLite;

namespace Proyecto1.Models;

[Table("Prestamos")]
public class Prestamo
{
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Relaciones almacenadas en SQLite
    [Indexed]
    public Guid ObjetoId { get; set; }

    [Indexed]
    public Guid PersonaId { get; set; }

    // Relaciones utilizadas por la aplicación
    [Ignore]
    public ObjetoItem Objeto { get; set; } = new();

    [Ignore]
    public Persona Persona { get; set; } = new();

    // Cantidad de unidades prestadas
    public int CantidadPrestada { get; set; } = 1;

    public DateTime FechaPrestamo { get; set; } = DateTime.Today;

    public DateTime FechaLimite { get; set; } =
        DateTime.Today.AddDays(7);

    // Fecha real de devolución
    public DateTime? FechaDevolucion { get; set; }

    public string Estado { get; set; } = "Prestado";

    // Propiedades calculadas
    [Ignore]
    public bool YaDevuelto => Estado == "Devuelto";

    [Ignore]
    public string EstadoActual =>
        Estado == "Prestado" &&
        FechaLimite.Date < DateTime.Today
            ? "Atrasado"
            : Estado;

    [Ignore]
    public Color ColorEstado => EstadoActual switch
    {
        "Devuelto" => Color.FromArgb("#16A34A"),
        "Atrasado" => Color.FromArgb("#DC2626"),
        _ => Color.FromArgb("#F59E0B")
    };

    [Ignore]
    public string NombreObjeto => Objeto.Nombre;

    [Ignore]
    public string NombrePersona =>
        $"Prestado a: {Persona.Nombre}";

    [Ignore]
    public string Fechas =>
        $"{FechaPrestamo:dd/MM/yyyy}  →  {FechaLimite:dd/MM/yyyy}";

    [Ignore]
    public string CantidadTexto =>
        CantidadPrestada == 1
            ? "1 unidad"
            : $"{CantidadPrestada} unidades";
}
