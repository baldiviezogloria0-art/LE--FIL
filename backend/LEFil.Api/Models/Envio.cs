using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Envio
{
    [Key]
    public long IdEnvio { get; set; }
    public long IdVenta { get; set; }
    public long IdDireccion { get; set; }
    public string? EmpresaTransporte { get; set; }
    public string? CodigoSeguimiento { get; set; }
    public DateTime? FechaEnvio { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public decimal CostoEnvio { get; set; }
    public EstadoEnvio Estado { get; set; }
}
