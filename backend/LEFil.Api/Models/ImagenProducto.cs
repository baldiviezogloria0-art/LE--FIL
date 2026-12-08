using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("imagen_producto")]
public class ImagenProducto
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdImagen { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        [MaxLength(500)]
        public string UrlImagen { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? TextoAlternativo { get; set; }

        [Required]
        public byte EsPrincipal { get; set; }
}
