using System.ComponentModel.DataAnnotations;

namespace LEFil.Api.Dtos;

// Estas clases describen los datos que llegan desde la página web.
// Separamos estos datos de las tablas para no recibir información de más.
public class RegistroRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [Required, MinLength(12), MaxLength(100)] public string Contrasena { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
}

public class LoginRequest
{
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [Required, MaxLength(100)] public string Contrasena { get; set; } = "";
}

public class AuthResponse
{
    public int IdUsuario { get; set; }
    public int? IdCliente { get; set; }
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
    public string Token { get; set; } = "";
}

public class CrearVentaRequest
{
    [Range(1, int.MaxValue)] public int IdCliente { get; set; }
    [Range(1, int.MaxValue)] public int IdUbicacion { get; set; }
    [Required, MinLength(1)] public List<LineaVentaRequest> Lineas { get; set; } = new();
    [Required, MaxLength(30)] public string MetodoPago { get; set; } = "";
    [MaxLength(100)] public string? ReferenciaPago { get; set; }
    [MaxLength(50)] public string? CodigoCupon { get; set; }
}

public class LineaVentaRequest
{
    [Range(1, int.MaxValue)] public int IdVariante { get; set; }
    [Range(1, 1000)] public int Cantidad { get; set; }
}

public class AjusteInventarioRequest
{
    [Range(1, int.MaxValue)] public int IdVariante { get; set; }
    [Range(1, int.MaxValue)] public int IdUbicacion { get; set; }
    [Required, MaxLength(20)] public string Tipo { get; set; } = "";
    [Range(1, 100000)] public int Cantidad { get; set; }
    [MaxLength(255)] public string? Motivo { get; set; }
}

public class CrearCompraRequest
{
    [Range(1, int.MaxValue)] public int IdProveedor { get; set; }
    [MaxLength(80)] public string? NumeroComprobante { get; set; }
    [Required, MinLength(1)] public List<LineaCompraRequest> Lineas { get; set; } = new();
}

public class LineaCompraRequest
{
    [Range(1, int.MaxValue)] public int IdVariante { get; set; }
    [Range(1, 100000)] public int Cantidad { get; set; }
    [Range(typeof(decimal), "0.01", "99999999")] public decimal CostoUnitario { get; set; }
}

public class ProductoCatalogoDto
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string PublicoObjetivo { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Marca { get; set; } = "";
    public List<VarianteCatalogoDto> Variantes { get; set; } = new();
    public List<string> Imagenes { get; set; } = new();
}

public class VarianteCatalogoDto
{
    public int IdVariante { get; set; }
    public string Sku { get; set; } = "";
    public string Talla { get; set; } = "";
    public string Color { get; set; } = "";
    public string Procedencia { get; set; } = "";
    public decimal Precio { get; set; }
}

public class CrearUsuarioRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = "";
    [Required, MinLength(12), MaxLength(100)] public string Contrasena { get; set; } = "";
    [Required, MaxLength(30)] public string Rol { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
}

public class CambiarEstadoUsuarioRequest
{
    [Required, MaxLength(10)] public string Estado { get; set; } = "";
}

public class ActualizarPerfilRequest
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = "";
    [Required, MaxLength(100)] public string Apellidos { get; set; } = "";
    [MaxLength(30)] public string? Telefono { get; set; }
    [MaxLength(30)] public string? DocumentoIdentidad { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    [MaxLength(500)] public string? Observaciones { get; set; }
}

public class DireccionRequest
{
    [MaxLength(50)] public string? Alias { get; set; }
    [Required, MaxLength(80)] public string Departamento { get; set; } = "";
    [Required, MaxLength(80)] public string Ciudad { get; set; } = "";
    [MaxLength(100)] public string? Zona { get; set; }
    [Required, MaxLength(255)] public string Direccion { get; set; } = "";
    [MaxLength(255)] public string? Referencia { get; set; }
    public bool EsPrincipal { get; set; }
}

public class CrearResenaRequest
{
    [Range(1, int.MaxValue)] public int IdProducto { get; set; }
    [Range(1, 5)] public byte Calificacion { get; set; }
    [MaxLength(1000)] public string? Comentario { get; set; }
}
