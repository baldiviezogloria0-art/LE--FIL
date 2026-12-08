using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Models;

[Table("favorito")]
[Index(nameof(IdCliente), nameof(IdProducto), IsUnique = true, Name = "uq_favorito_cliente_producto")]
public class Favorito
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdFavorito { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        public DateTime FechaAgregado { get; set; }
}
