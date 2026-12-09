using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class DetalleVenta
{
    [Key]
    public long IdDetalleVenta { get; set; }
    public long IdVenta { get; set; }
    public long IdVariante { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
}
