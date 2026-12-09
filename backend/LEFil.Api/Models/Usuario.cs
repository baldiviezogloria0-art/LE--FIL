using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Usuario
{
    [Key]
    public long IdUsuario { get; set; }
    public long IdRol { get; set; }
    [Required, MaxLength(100)]
    public string Nombres { get; set; } = "";
    [Required, MaxLength(100)]
    public string Apellidos { get; set; } = "";
    [Required, MaxLength(150)]
    public string Correo { get; set; } = "";
    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = "";
    public string? Telefono { get; set; }
    public EstadoRegistro Estado { get; set; }
    public DateTime FechaRegistro { get; set; }
}
