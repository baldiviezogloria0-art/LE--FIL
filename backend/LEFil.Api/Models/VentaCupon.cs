using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("venta_cupon")]
[Index(nameof(IdVenta), nameof(IdCupon), IsUnique = true, Name = "uq_venta_cupon")]
public class VentaCupon
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdVentaCupon { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [Required]
        public int IdCupon { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal DescuentoAplicado { get; set; }
}
