using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Departamento
{
    [Key]
    public long IdDepartamento { get; set; }
    [Required, MaxLength(80)]
    public string Nombre { get; set; } = "";
    [Required, MaxLength(10)]
    public string Codigo { get; set; } = "";
}
