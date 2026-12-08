using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("envio")]
[Index(nameof(IdVenta), IsUnique = true, Name = "UX_envio_id_venta")]
public class Envio
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEnvio { get; set; }

        [Required]
        public int IdVenta { get; set; }

        [Required]
        public int IdDireccion { get; set; }

        [MaxLength(100)]
        public string? EmpresaTransporte { get; set; }

        [MaxLength(100)]
        public string? CodigoSeguimiento { get; set; }

        [Required]
        public DateTime FechaEnvio { get; set; }

        [Required]
        public DateTime FechaEntrega { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal CostoEnvio { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
