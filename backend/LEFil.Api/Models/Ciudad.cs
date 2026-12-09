using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Ciudad
{
    [Key]
    public long IdCiudad { get; set; }
    public long IdDepartamento { get; set; }
    [Required, MaxLength(80)]
    public string Nombre { get; set; } = "";
}
