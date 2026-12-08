using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("proveedor")]
public class Proveedor
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdProveedor { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? TipoDocumento { get; set; }

        [MaxLength(40)]
        public string? NumeroDocumento { get; set; }

        [MaxLength(30)]
        public string? Telefono { get; set; }

        [MaxLength(150)]
        public string? Correo { get; set; }

        [Required]
        public string Pais { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Direccion { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
