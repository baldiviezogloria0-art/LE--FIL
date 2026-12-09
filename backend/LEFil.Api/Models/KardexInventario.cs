using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class KardexInventario
{
    [Key]
    public long IdKardex { get; set; }
    public long IdMovimiento { get; set; }
    public long? IdVenta { get; set; }
    public long? IdCompra { get; set; }
    public int StockAnterior { get; set; }
    public int StockPosterior { get; set; }
    public DateTime FechaRegistro { get; set; }
}
