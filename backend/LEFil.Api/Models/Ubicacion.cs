using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Ubicacion
{
    [Key]
    public long IdUbicacion { get; set; }
    public long IdCiudad { get; set; }
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = "";
    public TipoUbicacion Tipo { get; set; }
    public string? Direccion { get; set; }
    public EstadoRegistro Estado { get; set; }
}
