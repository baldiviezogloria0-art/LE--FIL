using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("cliente")]
[Index(nameof(IdUsuario), IsUnique = true, Name = "UX_cliente_id_usuario")]
[Index(nameof(DocumentoIdentidad), IsUnique = true, Name = "UX_cliente_documento_identidad")]
public class Cliente
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCliente { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [MaxLength(30)]
        public string? DocumentoIdentidad { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        [MaxLength(500)]
        public string? Observaciones { get; set; }
}
