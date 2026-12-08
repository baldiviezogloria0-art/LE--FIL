using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("pago")]
public class Pago
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPago { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [Required]
        public DateTime FechaPago { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Monto { get; set; }

        [Required]
        public string Metodo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Referencia { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
