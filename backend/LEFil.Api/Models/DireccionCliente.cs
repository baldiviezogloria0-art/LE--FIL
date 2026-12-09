using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class DireccionCliente
{
    [Key]
    public long IdDireccion { get; set; }
    public long IdCliente { get; set; }
    public long IdCiudad { get; set; }
    public string? Alias { get; set; }
    public string? Zona { get; set; }
    [Required]
    public string Direccion { get; set; } = "";
    public string? Referencia { get; set; }
    public bool EsPrincipal { get; set; }
}
