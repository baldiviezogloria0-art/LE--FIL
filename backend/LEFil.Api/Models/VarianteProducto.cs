using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("variante_producto")]
[Index(nameof(Sku), IsUnique = true, Name = "UX_variante_producto_sku")]
public class VarianteProducto
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdVariante { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        [MaxLength(80)]
        public string Sku { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Talla { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Color { get; set; } = string.Empty;

        [Required]
        public string Procedencia { get; set; } = string.Empty;

        [Required]
        [Precision(10, 2)]
        public decimal Precio { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Costo { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
