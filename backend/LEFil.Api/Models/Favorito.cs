using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Favorito
{
    [Key]
    public long IdFavorito { get; set; }
    public long IdCliente { get; set; }
    public long IdProducto { get; set; }
    public DateTime FechaAgregado { get; set; }
}
