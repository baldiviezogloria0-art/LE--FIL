using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Permiso
{
    [Key]
    public long IdPermiso { get; set; }
    [Required, MaxLength(80)]
    public string Codigo { get; set; } = "";
    [Required, MaxLength(50)]
    public string Modulo { get; set; } = "";
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public EstadoRegistro Estado { get; set; }
}
