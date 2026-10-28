using System.Collections.ObjectModel;
using Proyecto1.Models;

namespace Proyecto1.Services;

// Servicio en memoria: guarda los registros mientras la app está abierta.
// (Todavía no hay base de datos; al cerrar la app los datos se pierden.)
public static class DatosObjetos
{
    public static ObservableCollection<ObjetoItem> Objetos { get; } = new();
    public static ObservableCollection<Persona> Personas { get; } = new();
    public static ObservableCollection<Prestamo> Prestamos { get; } = new();
    public static ObservableCollection<Intercambio> Intercambios { get; } = new();
}
