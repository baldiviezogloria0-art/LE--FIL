using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("cupon")]
[Index(nameof(Codigo), IsUnique = true, Name = "UX_cupon_codigo")]
public class Cupon
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCupon { get; set; }

        [Required]
        [MaxLength(50)]
        public string Codigo { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Descripcion { get; set; }

        [Required]
        public string TipoDescuento { get; set; } = string.Empty;

        [Required]
        [Precision(10, 2)]
        public decimal Valor { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public int UsosMaximos { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
