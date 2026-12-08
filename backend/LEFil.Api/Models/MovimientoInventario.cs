using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("movimiento_inventario")]
public class MovimientoInventario
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMovimiento { get; set; }

        [Required]
        public int IdVariante { get; set; }

        [Required]
        public int IdUbicacion { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        public int Cantidad { get; set; }

        [MaxLength(255)]
        public string? Motivo { get; set; }

        [Required]
        public DateTime FechaMovimiento { get; set; }
}
