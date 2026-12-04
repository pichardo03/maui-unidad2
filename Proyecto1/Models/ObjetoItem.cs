
using SQLite;

namespace Proyecto1.Models;

public enum EstadoInventario
{
    Disponible,
    PocasUnidades,
    Agotado
}

[Table("Objetos")]
public class ObjetoItem
{
    // Identificador único del objeto
    [PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Información del objeto
    [Unique]
    [NotNull]
    public string Nombre { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public string? RutaImagen { get; set; }

    // Inventario almacenado en SQLite
    public int CantidadTotal { get; set; }

    public int CantidadDisponible { get; set; }

    // Propiedades calculadas
    [Ignore]
    public int CantidadPrestada =>
        CantidadTotal - CantidadDisponible;

    [Ignore]
    public EstadoInventario Estado
    {
        get
        {
            if (CantidadDisponible <= 0)
                return EstadoInventario.Agotado;

            int umbral = Math.Max(
                1,
                (int)Math.Ceiling(CantidadTotal * 0.25)
            );

            return CantidadDisponible <= umbral
                ? EstadoInventario.PocasUnidades
                : EstadoInventario.Disponible;
        }
    }

    [Ignore]
    public string EstadoTexto => Estado switch
    {
        EstadoInventario.Agotado => "Agotado",
        EstadoInventario.PocasUnidades => "Pocas unidades",
        _ => "Disponible"
    };

    [Ignore]
    public bool EstaAgotado =>
        Estado == EstadoInventario.Agotado;

    [Ignore]
    public bool TienePocasUnidades =>
        Estado == EstadoInventario.PocasUnidades;

    [Ignore]
    public bool HayDisponibles =>
        CantidadDisponible > 0;

    // Propiedades de imagen
    [Ignore]
    public bool TieneImagen =>
        !string.IsNullOrEmpty(RutaImagen);

    [Ignore]
    public bool SinImagen => !TieneImagen;
}
