using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Compra
{
    [Key]
    public long IdCompra { get; set; }
    public long IdProveedor { get; set; }
    public long IdUsuario { get; set; }
    public DateTime FechaCompra { get; set; }
    public string? NumeroComprobante { get; set; }
    public EstadoCompra Estado { get; set; }
}
