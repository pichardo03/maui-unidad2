using Microsoft.Maui.Graphics;

namespace Proyecto1.Models;

public class Prestamo
{
    // Identificador único del préstamo (sirve para localizarlo al devolver)
    public Guid Id { get; set; } = Guid.NewGuid();

    public ObjetoItem Objeto { get; set; } = new();
    public Persona Persona { get; set; } = new();

    // Unidades prestadas en este préstamo
    public int CantidadPrestada { get; set; } = 1;

    public DateTime FechaPrestamo { get; set; } = DateTime.Today;
    public DateTime FechaLimite { get; set; } = DateTime.Today.AddDays(7);

    // Fecha real de devolución (null mientras no se haya devuelto)
    public DateTime? FechaDevolucion { get; set; }

    public string Estado { get; set; } = "Prestado";

    // Evita que una misma devolución sume dos veces al inventario
    public bool YaDevuelto => Estado == "Devuelto";

    public string EstadoActual =>
        Estado == "Prestado" && FechaLimite.Date < DateTime.Today
            ? "Atrasado"
            : Estado;

    public Color ColorEstado => EstadoActual switch
    {
        "Devuelto" => Color.FromArgb("#16A34A"),
        "Atrasado" => Color.FromArgb("#DC2626"),
        _ => Color.FromArgb("#F59E0B")
    };

    public string NombreObjeto => Objeto.Nombre;
    public string NombrePersona => $"Prestado a: {Persona.Nombre}";
    public string Fechas =>
        $"{FechaPrestamo:dd/MM/yyyy}  →  {FechaLimite:dd/MM/yyyy}";

    // Nuevo: texto para mostrar la cantidad en el listado
    public string CantidadTexto =>
        CantidadPrestada == 1 ? "1 unidad" : $"{CantidadPrestada} unidades";
}