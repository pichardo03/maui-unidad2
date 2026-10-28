namespace Proyecto1.Models;

public class Intercambio
{
    public ObjetoItem ObjetoOfrecido { get; set; } = new();
    public string ObjetoRecibido { get; set; } = "";
    public Persona Persona { get; set; } = new();
    public DateTime Fecha { get; set; } = DateTime.Today;

    public string NombreOfrecido => $"Doy: {ObjetoOfrecido.Nombre}";
    public string NombreRecibido => $"Recibo: {ObjetoRecibido}";
    public string NombrePersona => $"Con: {Persona.Nombre}";
    public string FechaTexto => Fecha.ToString("dd/MM/yyyy");
}
