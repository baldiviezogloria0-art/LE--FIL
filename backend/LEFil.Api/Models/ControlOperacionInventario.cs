using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("control_operacion_inventario")]
[Index(nameof(TipoOperacion), nameof(IdReferencia), IsUnique = true, Name = "uq_control_operacion")]
public class ControlOperacionInventario
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdControl { get; set; }

        [Required]
        public string TipoOperacion { get; set; } = string.Empty;

        [Required]
        public int IdReferencia { get; set; }

        [Required]
        public int IdUbicacion { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public DateTime FechaProcesamiento { get; set; }
}
