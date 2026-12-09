using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class MovimientoInventario
{
    [Key]
    public long IdMovimiento { get; set; }
    public long IdVariante { get; set; }
    public long IdUbicacion { get; set; }
    public long IdUsuario { get; set; }
    public TipoMovimiento Tipo { get; set; }
    public int Cantidad { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaMovimiento { get; set; }
}
