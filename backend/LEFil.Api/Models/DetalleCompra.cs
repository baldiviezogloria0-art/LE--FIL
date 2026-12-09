using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class DetalleCompra
{
    [Key]
    public long IdDetalleCompra { get; set; }
    public long IdCompra { get; set; }
    public long IdVariante { get; set; }
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
}
