using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Models;

public class Proveedor
{
    [Key]
    public long IdProveedor { get; set; }
    [Required, MaxLength(150)]
    public string Nombre { get; set; } = "";
    public string? TipoDocumento { get; set; }
    public string? NumeroDocumento { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public PaisOrigen Pais { get; set; }
    public string? Direccion { get; set; }
    public EstadoRegistro Estado { get; set; }
}
