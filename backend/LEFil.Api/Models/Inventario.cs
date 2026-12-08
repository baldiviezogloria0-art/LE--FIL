using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("inventario")]
[Index(nameof(IdVariante), nameof(IdUbicacion), IsUnique = true, Name = "uq_inventario_variante_ubicacion")]
public class Inventario
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdInventario { get; set; }

        [Required]
        public int IdVariante { get; set; }

        [Required]
        public int IdUbicacion { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        public int StockMinimo { get; set; }

        [Required]
        public DateTime FechaActualizacion { get; set; }
}
