using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class ControlOperacionInventario
{
    [Key]
    public long IdControl { get; set; }
    public long? IdVenta { get; set; }
    public long? IdCompra { get; set; }
    public long IdUbicacion { get; set; }
    public long IdUsuario { get; set; }
    public DateTime FechaProcesamiento { get; set; }
}
