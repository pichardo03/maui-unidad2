
using SQLite;

namespace Proyecto1.Models;

[Table("Intercambios")]
public class Intercambio
{
    // Identificador único del intercambio
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Relaciones almacenadas en SQLite
    [Indexed]
    public Guid ObjetoOfrecidoId { get; set; }

    [Indexed]
    public Guid PersonaId { get; set; }

    // Relaciones utilizadas por la aplicación
    [Ignore]
    public ObjetoItem ObjetoOfrecido { get; set; } = new();

    [NotNull]
    public string ObjetoRecibido { get; set; } = "";

    [Ignore]
    public Persona Persona { get; set; } = new();

    public DateTime Fecha { get; set; } = DateTime.Today;

    // Propiedades calculadas para el listado
    [Ignore]
    public string NombreOfrecido =>
        $"Doy: {ObjetoOfrecido.Nombre}";

    [Ignore]
    public string NombreRecibido =>
        $"Recibo: {ObjetoRecibido}";

    [Ignore]
    public string NombrePersona =>
        $"Con: {Persona.Nombre}";

    [Ignore]
    public string FechaTexto =>
        Fecha.ToString("dd/MM/yyyy");
}
