using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class DetalleReserva
{
    [Key]
    public long IdDetalleReserva { get; set; }
    public long IdReserva { get; set; }
    public long IdVariante { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}
