using System.ComponentModel.DataAnnotations;
using LEFil.Api.Models;

namespace LEFil.Api.Dtos;

public class CrearMiReservaRequest
{
    public DateTimeOffset? FechaVencimiento { get; set; }
    [MaxLength(500)] public string? Observaciones { get; set; }
    [Required] public List<ReservaDetalleRequest> Detalles { get; set; } = [];
}

public class MisReservasResumenDto
{
    public long IdReserva { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public EstadoReserva Estado { get; set; }
    public string? Observaciones { get; set; }
    public decimal Total { get; set; }
    public int TotalUnidades { get; set; }
    public List<MisReservasDetalleDto> Detalles { get; set; } = [];
}

public class MisReservasDetalleDto
{
    public long IdDetalleReserva { get; set; }
    public long IdVariante { get; set; }
    public long IdProducto { get; set; }
    public string Producto { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Talla { get; set; } = "";
    public string Color { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
