
namespace Proyecto1.Services;

public class ResultadoOperacion
{
    public bool Exito { get; init; }

    public string Mensaje { get; init; } = "";

    public static ResultadoOperacion Ok(
        string mensaje = "")
    {
        return new ResultadoOperacion
        {
            Exito = true,
            Mensaje = mensaje
        };
    }

    public static ResultadoOperacion Error(
        string mensaje)
    {
        return new ResultadoOperacion
        {
            Exito = false,
            Mensaje = mensaje
        };
    }
}
