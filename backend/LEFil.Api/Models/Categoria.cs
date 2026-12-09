using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Categoria
{
    [Key]
    public long IdCategoria { get; set; }
    [Required, MaxLength(80)]
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public EstadoRegistro Estado { get; set; }
}
