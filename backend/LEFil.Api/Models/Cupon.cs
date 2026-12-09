using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Cupon
{
    [Key]
    public long IdCupon { get; set; }
    [Required, MaxLength(50)]
    public string Codigo { get; set; } = "";
    public string? Descripcion { get; set; }
    public TipoDescuento TipoDescuento { get; set; }
    public decimal Valor { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int UsosMaximos { get; set; }
    public EstadoRegistro Estado { get; set; }
}
