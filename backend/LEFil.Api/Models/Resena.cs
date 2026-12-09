using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Resena
{
    [Key]
    public long IdResena { get; set; }
    public long IdCliente { get; set; }
    public long IdProducto { get; set; }
    public short Calificacion { get; set; }
    public string? Comentario { get; set; }
    public DateTime FechaResena { get; set; }
    public EstadoResena Estado { get; set; }
}
