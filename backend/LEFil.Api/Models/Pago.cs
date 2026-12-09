using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Pago
{
    [Key]
    public long IdPago { get; set; }
    public long IdVenta { get; set; }
    public DateTime FechaPago { get; set; }
    public decimal Monto { get; set; }
    public MetodoPago Metodo { get; set; }
    public string? Referencia { get; set; }
    public EstadoPago Estado { get; set; }
}
