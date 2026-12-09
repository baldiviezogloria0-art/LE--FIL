using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Inventario
{
    [Key]
    public long IdInventario { get; set; }
    public long IdVariante { get; set; }
    public long IdUbicacion { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public DateTime FechaActualizacion { get; set; }
}
