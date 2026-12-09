using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Producto
{
    [Key]
    public long IdProducto { get; set; }
    public long IdCategoria { get; set; }
    public long IdMarca { get; set; }
    [Required, MaxLength(150)]
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public PublicoObjetivo PublicoObjetivo { get; set; }
    public EstadoRegistro Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
}
