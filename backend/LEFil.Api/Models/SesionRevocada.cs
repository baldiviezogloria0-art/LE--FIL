using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class SesionRevocada
{
    [Key]
    public long IdSesionRevocada { get; set; }

    [Required, MaxLength(100)]
    public string Jti { get; set; } = "";

    public long IdUsuario { get; set; }
    public DateTime FechaRevocacion { get; set; }
    public DateTime FechaExpiracion { get; set; }
}
