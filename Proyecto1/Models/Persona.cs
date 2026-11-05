namespace Proyecto1.Models;

public class Persona
{
    public string Nombre { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Correo { get; set; } = "";

    public bool TieneCorreo => !string.IsNullOrWhiteSpace(Correo);
}
