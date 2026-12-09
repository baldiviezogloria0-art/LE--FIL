using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Reserva
{
    [Key]
    public long IdReserva { get; set; }
    public long IdCliente { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public EstadoReserva Estado { get; set; }
    public string? Observaciones { get; set; }
}
