using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Cliente
{
    [Key]
    public long IdCliente { get; set; }
    public long IdUsuario { get; set; }
    public string? DocumentoIdentidad { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public string? Observaciones { get; set; }
}
