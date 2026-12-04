
using SQLite;

namespace Proyecto1.Models;

[Table("Personas")]
public class Persona
{
    // Identificador único de la persona
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Información personal
    [NotNull]
    public string Nombre { get; set; } = "";

    // Evita registrar teléfonos duplicados
    [Unique]
    [NotNull]
    public string Telefono { get; set; } = "";

    public string Correo { get; set; } = "";

    // Propiedad calculada para la interfaz
    [Ignore]
    public bool TieneCorreo =>
        !string.IsNullOrWhiteSpace(Correo);
}
