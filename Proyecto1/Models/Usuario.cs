
using SQLite;

namespace Proyecto1.Models;

[Table("Usuarios")]
public class Usuario
{
    [PrimaryKey]
    [AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string NombreCompleto { get; set; } = "";

    [Unique]
    [NotNull]
    public string NombreUsuario { get; set; } = "";

    [Unique]
    [NotNull]
    public string Correo { get; set; } = "";

    [NotNull]
    public string PasswordHash { get; set; } = "";

    [NotNull]
    public string PasswordSalt { get; set; } = "";

    public DateTime FechaRegistro { get; set; } =
        DateTime.Now;

    public bool Activo { get; set; } = true;
}
