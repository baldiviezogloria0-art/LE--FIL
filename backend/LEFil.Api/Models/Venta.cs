using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Venta
{
    [Key]
    public long IdVenta { get; set; }
    public long IdCliente { get; set; }
    public long IdUsuario { get; set; }
    public DateTime FechaVenta { get; set; }
    public EstadoVenta Estado { get; set; }
}
