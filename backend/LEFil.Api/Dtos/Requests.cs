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
public record CrearVentaRequest(long IdCliente, long IdUbicacion, MetodoPago MetodoPago, List<VentaDetalleRequest> Detalles, long? IdDireccion = null, string? CodigoCupon = null, long? IdReserva = null);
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
public record ReservaDetalleRequest(long IdVariante, int Cantidad);
public record ReservaRequest(long IdCliente, DateTimeOffset FechaReserva, DateTimeOffset FechaVencimiento, EstadoReserva Estado, List<ReservaDetalleRequest> Detalles, string? Observaciones);
public record ActualizarPagoRequest(MetodoPago Metodo, EstadoPago Estado, string? Referencia);

public class CrearUsuarioAdminRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [Required, MinLength(8)] public string Contrasena { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
    [Required] public long IdRol { get; set; }
}

public class ActualizarUsuarioAdminRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
}

public class CambiarRolUsuarioRequest
{
    [Required] public long IdRol { get; set; }
}

public class CambiarEstadoUsuarioRequest
{
    [Required] public EstadoRegistro Estado { get; set; }
}

public class CrearClienteAdminRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [Required, MinLength(8)] public string Contrasena { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
    [MaxLength(30)] public string? DocumentoIdentidad { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    [MaxLength(500)] public string? Observaciones { get; set; }
}

public class ActualizarClienteAdminRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
    [MaxLength(30)] public string? DocumentoIdentidad { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    [MaxLength(500)] public string? Observaciones { get; set; }
}

public class DireccionClienteRequest
{
    [Required] public long IdCiudad { get; set; }
    [MaxLength(50)] public string? Alias { get; set; }
    [MaxLength(100)] public string? Zona { get; set; }
    [Required, MaxLength(255)] public string Direccion { get; set; } = "";
    [MaxLength(255)] public string? Referencia { get; set; }
    public bool EsPrincipal { get; set; }
}

public class DireccionClienteAdminRequest
{
    [Required] public long IdCliente { get; set; }
    [Required] public long IdCiudad { get; set; }
    [MaxLength(50)] public string? Alias { get; set; }
    [MaxLength(100)] public string? Zona { get; set; }
    [Required, MaxLength(255)] public string Direccion { get; set; } = "";
    [MaxLength(255)] public string? Referencia { get; set; }
    public bool EsPrincipal { get; set; }
}

public class CategoriaRequest
{
    [Required, MaxLength(100)] public string Nombre { get; set; } = "";
    [MaxLength(255)] public string? Descripcion { get; set; }
    public EstadoRegistro Estado { get; set; } = EstadoRegistro.ACTIVO;
}

public class ProductoRequest
{
    [Required] public long IdCategoria { get; set; }
    [Required] public long IdMarca { get; set; }
    [Required, MaxLength(150)] public string Nombre { get; set; } = "";
    [MaxLength(500)] public string? Descripcion { get; set; }
    public PublicoObjetivo PublicoObjetivo { get; set; } = PublicoObjetivo.UNISEX;
    public EstadoRegistro Estado { get; set; } = EstadoRegistro.ACTIVO;
}

public class CambiarEstadoProductoRequest
{
    [Required] public EstadoRegistro Estado { get; set; }
}

public class VarianteProductoRequest
{
    [Required] public long IdProducto { get; set; }
    [Required] public long IdTalla { get; set; }
    [Required] public long IdColor { get; set; }
    [Required, MaxLength(60)] public string Sku { get; set; } = "";
    [Required] public decimal Precio { get; set; }
    [Required] public decimal Costo { get; set; }
    public Procedencia Procedencia { get; set; } = Procedencia.BOLIVIA;
    public EstadoRegistro Estado { get; set; } = EstadoRegistro.ACTIVO;
}
