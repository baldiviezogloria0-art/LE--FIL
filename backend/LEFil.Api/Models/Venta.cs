using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("venta")]
public class Venta
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdVenta { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public DateTime FechaVenta { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Subtotal { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Descuento { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Total { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
