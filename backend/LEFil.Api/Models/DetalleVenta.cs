using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("detalle_venta")]
public class DetalleVenta
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetalleVenta { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [Required]
        public int IdVariante { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Descuento { get; set; }
}
