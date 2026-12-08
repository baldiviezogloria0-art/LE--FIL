using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("detalle_reserva")]
public class DetalleReserva
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDetalleReserva { get; set; }

        [Required]
        public int IdReserva { get; set; }

        [Required]
        public int IdVariante { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal PrecioUnitario { get; set; }
}
