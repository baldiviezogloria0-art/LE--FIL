using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("compra")]
public class Compra
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCompra { get; set; }

        [Required]
        public int IdProveedor { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public DateTime FechaCompra { get; set; }

        [MaxLength(80)]
        public string? NumeroComprobante { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Total { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
