using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class VarianteProducto
{
    [Key]
    public long IdVariante { get; set; }
    public long IdProducto { get; set; }
    public long IdTalla { get; set; }
    public long IdColor { get; set; }
    [Required, MaxLength(80)]
    public string Sku { get; set; } = "";
    public Procedencia Procedencia { get; set; }
    public decimal Precio { get; set; }
    public decimal Costo { get; set; }
    public EstadoRegistro Estado { get; set; }
}
