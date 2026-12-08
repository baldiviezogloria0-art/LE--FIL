using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("direccion_cliente")]
public class DireccionCliente
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDireccion { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [MaxLength(50)]
        public string? Alias { get; set; }

        [Required]
        [MaxLength(80)]
        public string Departamento { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string Ciudad { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Zona { get; set; }

        [Required]
        [MaxLength(255)]
        public string Direccion { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Referencia { get; set; }

        [Required]
        public byte EsPrincipal { get; set; }
}
