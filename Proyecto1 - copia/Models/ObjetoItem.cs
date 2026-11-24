namespace Proyecto1.Models;

public enum EstadoInventario
{
    Disponible,
    PocasUnidades,
    Agotado
}

public class ObjetoItem
{
    // Identificador único para relacionar préstamos con este objeto
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string? RutaImagen { get; set; }

    // Inventario
    public int CantidadTotal { get; set; }
    public int CantidadDisponible { get; set; }

    // Calculadas (no se guardan, se derivan de las anteriores)
    public int CantidadPrestada => CantidadTotal - CantidadDisponible;

    public EstadoInventario Estado
    {
        get
        {
            if (CantidadDisponible <= 0)
                return EstadoInventario.Agotado;

            // "Pocas unidades" = queda el 25 % o menos del total (mínimo 1 unidad)
            int umbral = Math.Max(1, (int)Math.Ceiling(CantidadTotal * 0.25));
            return CantidadDisponible <= umbral
                ? EstadoInventario.PocasUnidades
                : EstadoInventario.Disponible;
        }
    }

    public string EstadoTexto => Estado switch
    {
        EstadoInventario.Agotado => "Agotado",
        EstadoInventario.PocasUnidades => "Pocas unidades",
        _ => "Disponible"
    };

    public bool EstaAgotado => Estado == EstadoInventario.Agotado;
    public bool TienePocasUnidades => Estado == EstadoInventario.PocasUnidades;
    public bool HayDisponibles => CantidadDisponible > 0;

    // Imagen (existente, sin cambios)
    public bool TieneImagen => !string.IsNullOrEmpty(RutaImagen);
    public bool SinImagen => !TieneImagen;
}