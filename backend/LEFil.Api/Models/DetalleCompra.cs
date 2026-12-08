using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("detalle_compra")]
public class DetalleCompra
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetalleCompra { get; set; }

        [Required]
        public int IdCompra { get; set; }

        [Required]
        public int IdVariante { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal CostoUnitario { get; set; }
}
