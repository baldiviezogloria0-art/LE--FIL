using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LeFilDbContext _db;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly SeguridadService _seguridadService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(LeFilDbContext db, IPasswordHasher<Usuario> passwordHasher, SeguridadService seguridadService, ILogger<AuthController>? logger = null)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _seguridadService = seguridadService;
        _logger = logger ?? NullLogger<AuthController>.Instance;
    }

    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<IActionResult> Register(RegistroRequest request, CancellationToken cancellationToken)
    {
        var correo = request.Correo.Trim().ToLowerInvariant();
        var contrasena = request.Contrasena ?? string.Empty;

        var mensajeContrasena = ValidarContrasena(contrasena);
        if (mensajeContrasena != null)
        {
            return BadRequest(new { mensaje = mensajeContrasena });
        }

        var correoExiste = await _db.Usuarios.AnyAsync(x => x.Correo == correo, cancellationToken);
        if (correoExiste)
        {
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo." });
        }

        var rolCliente = await _db.Roles.SingleOrDefaultAsync(x => x.Nombre == "CLIENTE", cancellationToken);
        if (rolCliente == null || rolCliente.Estado != EstadoRegistro.ACTIVO)
        {
            _logger.LogError("Registro no disponible: el rol CLIENTE no existe o no está activo.");
            return StatusCode(503, new { mensaje = "El registro no está disponible temporalmente. Contacta al administrador." });
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var usuario = new Usuario
        {
            IdRol = rolCliente.IdRol,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Correo = correo,
            Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim(),
            Estado = EstadoRegistro.ACTIVO,
            FechaRegistro = DateTime.UtcNow
        };

        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, contrasena);
        _db.Usuarios.Add(usuario);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);

            var cliente = new Cliente
            {
                IdUsuario = usuario.IdUsuario
            };
            _db.Clientes.Add(cliente);
            await _db.SaveChangesAsync(cancellationToken);

            // Generar el JWT antes de confirmar para evitar guardar una cuenta
            // cuya sesión no se pudo emitir por un error de configuración.
            var token = _seguridadService.GenerarToken(usuario, rolCliente.Nombre);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new AuthResponse(usuario.IdUsuario, $"{usuario.Nombres} {usuario.Apellidos}", rolCliente.Nombre, token));
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg
                                           && pg.SqlState == PostgresErrorCodes.UniqueViolation
                                           && string.Equals(pg.TableName, "usuario", StringComparison.OrdinalIgnoreCase)
                                           && pg.ConstraintName?.Contains("correo", StringComparison.OrdinalIgnoreCase) == true)
        {
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo." });
        }
        catch (DbUpdateException ex)
        {
            var pg = ex.InnerException as PostgresException;
            // No registrar datos personales, contraseñas, consultas ni detalles de valores.
            _logger.LogError("Error al registrar usuario. SQLSTATE: {SqlState}; tabla: {Tabla}; restricción: {Restriccion}",
                pg?.SqlState, pg?.TableName, pg?.ConstraintName);
            return StatusCode(500, new { mensaje = "No se pudo guardar la cuenta. Contacta al administrador para revisar la base de datos." });
        }
    }

    [Authorize]
    [HttpGet("sesion")]
    public async Task<IActionResult> ObtenerSesionActual(CancellationToken cancellationToken)
    {
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        if (idUsuario == null)
        {
            return Unauthorized(new { mensaje = "El token no es válido." });
        }

        var usuario = await _db.Usuarios.AsNoTracking().SingleOrDefaultAsync(x => x.IdUsuario == idUsuario.Value, cancellationToken);
        if (usuario == null || usuario.Estado != EstadoRegistro.ACTIVO)
        {
            return Unauthorized(new { mensaje = "La sesión ya no es válida." });
        }

        var rol = await _seguridadService.ObtenerNombreRolAsync(usuario.IdRol, cancellationToken);
        var permisos = await _seguridadService.ObtenerPermisosPorRolAsync(usuario.IdRol, cancellationToken);
        var tienePerfilCliente = await _db.Clientes.AsNoTracking().AnyAsync(x => x.IdUsuario == usuario.IdUsuario, cancellationToken);

        return Ok(new
        {
            usuario.IdUsuario,
            usuario.Nombres,
            usuario.Apellidos,
            nombre = $"{usuario.Nombres} {usuario.Apellidos}",
            usuario.Correo,
            usuario.Telefono,
            rol,
            esPersonal = rol != "CLIENTE" && !string.IsNullOrWhiteSpace(rol),
            tienePerfilCliente,
            permisos
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var correo = request.Correo.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.Correo == correo, cancellationToken);

        if (usuario == null || usuario.Estado != EstadoRegistro.ACTIVO)
        {
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
        }

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, request.Contrasena);
        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
        }

        var rol = await _db.Roles.SingleOrDefaultAsync(x => x.IdRol == usuario.IdRol, cancellationToken);
        if (rol == null || rol.Estado != EstadoRegistro.ACTIVO)
        {
            return Unauthorized(new { mensaje = "El usuario no tiene un rol activo asignado." });
        }

        var token = _seguridadService.GenerarToken(usuario, rol.Nombre);
        var respuesta = new AuthResponse(usuario.IdUsuario, $"{usuario.Nombres} {usuario.Apellidos}", rol.Nombre, token);
        return Ok(respuesta);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        var jti = SeguridadService.ObtenerJti(User);

        if (idUsuario == null || string.IsNullOrWhiteSpace(jti))
        {
            return Unauthorized(new { mensaje = "El token no es válido." });
        }

        var fechaExpiracion = ObtenerFechaExpiracionDelTokenActual();
        if (fechaExpiracion == null)
        {
            return BadRequest(new { mensaje = "No se pudo cerrar la sesión." });
        }

        await _seguridadService.RevocarTokenAsync(jti, idUsuario.Value, fechaExpiracion.Value, cancellationToken);
        return Ok(new { mensaje = "Sesión cerrada correctamente." });
    }

    private DateTime? ObtenerFechaExpiracionDelTokenActual()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        return SeguridadService.ObtenerFechaExpiracionUtc(token);
    }

    private static string? ValidarContrasena(string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8)
        {
            return "La contraseña debe tener al menos 8 caracteres.";
        }

        var tieneLetra = contrasena.Any(char.IsLetter);
        var tieneNumero = contrasena.Any(char.IsDigit);
        if (!tieneLetra || !tieneNumero)
        {
            return "La contraseña debe incluir al menos una letra y un número.";
        }

        return null;
    }
}
