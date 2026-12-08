using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("kardex_inventario")]
[Index(nameof(IdMovimiento), IsUnique = true, Name = "uq_kardex_movimiento")]
public class KardexInventario
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdKardex { get; set; }

        [Required]
        public int IdMovimiento { get; set; }

        [Required]
        public int StockAnterior { get; set; }

        [Required]
        public int StockPosterior { get; set; }

        [Required]
        public string ReferenciaTipo { get; set; } = string.Empty;

        [Required]
        public int ReferenciaId { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; }
}
