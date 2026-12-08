using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("reserva")]
public class Reserva
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdReserva { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public DateTime FechaReserva { get; set; }

        [Required]
        public DateTime FechaVencimiento { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Observaciones { get; set; }
}
