using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Talla
{
    [Key]
    public long IdTalla { get; set; }
    [Required, MaxLength(30)]
    public string Codigo { get; set; } = "";
    public string? Descripcion { get; set; }
    public short OrdenVisual { get; set; }
}
