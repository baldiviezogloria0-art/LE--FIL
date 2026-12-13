namespace LEFil.Api.Servicios;

// Resultado simple para que los controladores sepan qué respuesta HTTP devolver.
public class ResultadoServicio<T>
{
    public bool Exito { get; private set; }
    public bool NoEncontrado { get; private set; }
    public bool Conflicto { get; private set; }
    public string? Mensaje { get; private set; }
    public T? Dato { get; private set; }

    public static ResultadoServicio<T> Ok(T dato)
    {
        return new ResultadoServicio<T> { Exito = true, Dato = dato };
    }

    public static ResultadoServicio<T> NoEncontradoResultado(string mensaje)
    {
        return new ResultadoServicio<T> { NoEncontrado = true, Mensaje = mensaje };
    }

    public static ResultadoServicio<T> Error(string mensaje, bool conflicto = false)
    {
        return new ResultadoServicio<T> { Mensaje = mensaje, Conflicto = conflicto };
    }
}
