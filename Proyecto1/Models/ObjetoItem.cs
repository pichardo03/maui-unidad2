namespace Proyecto1.Models;

public class ObjetoItem
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string? RutaImagen { get; set; }

    public bool TieneImagen => !string.IsNullOrEmpty(RutaImagen);
    public bool SinImagen => !TieneImagen;
}
