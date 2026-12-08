using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("ubicacion")]
public class Ubicacion
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUbicacion { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Tipo { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Direccion { get; set; }

        [MaxLength(80)]
        public string? Ciudad { get; set; }

        [MaxLength(80)]
        public string? Departamento { get; set; }

        [Required]
        public string Estado { get; set; } = string.Empty;
}
