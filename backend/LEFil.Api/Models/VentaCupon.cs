using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class VentaCupon
{
    [Key]
    public long IdVentaCupon { get; set; }
    public long IdVenta { get; set; }
    public long IdCupon { get; set; }
    public decimal DescuentoAplicado { get; set; }
}
