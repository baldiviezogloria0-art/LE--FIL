using System.ComponentModel.DataAnnotations;
using LEFil.Api.Models;

namespace LEFil.Api.Dtos;

public class RegistroRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [Required, MinLength(8)] public string Contrasena { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
}

public class LoginRequest
{
    [Required, EmailAddress] public string Correo { get; set; } = "";
    [Required] public string Contrasena { get; set; } = "";
}

public record AuthResponse(long IdUsuario, string Nombre, string Rol, string Token);
public record VentaDetalleRequest(long IdVariante, int Cantidad);
public record CrearVentaRequest(long IdCliente, long IdUbicacion, MetodoPago MetodoPago, List<VentaDetalleRequest> Detalles, long? IdDireccion = null, string? CodigoCupon = null);
public record CompraDetalleRequest(long IdVariante, int Cantidad, decimal CostoUnitario);
public record CrearCompraRequest(long IdProveedor, long IdUbicacion, string? NumeroComprobante, List<CompraDetalleRequest> Detalles);

public class ActualizarPerfilRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
    [MaxLength(30)] public string? DocumentoIdentidad { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    [MaxLength(500)] public string? Observaciones { get; set; }
}

public record AjusteInventarioRequest(long IdVariante, long IdUbicacion, TipoMovimiento Tipo, int Cantidad, string? Motivo);
