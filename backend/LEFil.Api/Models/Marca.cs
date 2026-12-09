using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Marca
{
    [Key]
    public long IdMarca { get; set; }
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public EstadoRegistro Estado { get; set; }
}
