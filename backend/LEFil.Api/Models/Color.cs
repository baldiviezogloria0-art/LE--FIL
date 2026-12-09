using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Color
{
    [Key]
    public long IdColor { get; set; }
    [Required, MaxLength(50)]
    public string Nombre { get; set; } = "";
    public string? CodigoHex { get; set; }
}
