using Microsoft.Maui.Graphics;

namespace Proyecto1.Models;

public class Prestamo
{
    public ObjetoItem Objeto { get; set; } = new();
    public Persona Persona { get; set; } = new();
    public DateTime FechaPrestamo { get; set; } = DateTime.Today;
    public DateTime FechaLimite { get; set; } = DateTime.Today.AddDays(7);

    // Prestado / Devuelto (Atrasado se calcula con la fecha límite)
    public string Estado { get; set; } = "Prestado";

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
}
