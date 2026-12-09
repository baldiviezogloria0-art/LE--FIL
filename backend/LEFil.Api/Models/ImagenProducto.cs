using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class ImagenProducto
{
    [Key]
    public long IdImagen { get; set; }
    public long IdProducto { get; set; }
    [Required, MaxLength(500)]
    public string UrlImagen { get; set; } = "";
    public string? TextoAlternativo { get; set; }
    public bool EsPrincipal { get; set; }
}
