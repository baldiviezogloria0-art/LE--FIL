using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Rol
{
    [Key]
    public long IdRol { get; set; }
    [Required, MaxLength(50)]
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public EstadoRegistro Estado { get; set; }
}
