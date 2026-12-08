using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("resena")]
public class Resena
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdResena { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        public byte Calificacion { get; set; }

        [MaxLength(1000)]
        public string? Comentario { get; set; }

        [Required]
        public DateTime FechaResena { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
