using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LeFilDbContext _db;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly IConfiguration _config;

    public AuthController(LeFilDbContext db, IPasswordHasher<Usuario> passwordHasher, IConfiguration config)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _config = config;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Register(RegistroRequest request, CancellationToken cancellationToken)
    {
        var email = request.Correo.Trim().ToLowerInvariant();
        if (await _db.Usuarios.AnyAsync(x => x.Correo == email, cancellationToken))
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo." });

        var role = await _db.Roles.SingleOrDefaultAsync(x => x.Nombre == "CLIENTE", cancellationToken);
        if (role is null) return Problem("Falta agregar el rol CLIENTE con el script de datos iniciales.", statusCode: 500);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var user = new Usuario
        {
            IdRol = role.IdRol,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Correo = email,
            Telefono = request.Telefono?.Trim(),
            Estado = EstadoRegistro.ACTIVO,
            FechaRegistro = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Contrasena);
        _db.Usuarios.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        _db.Clientes.Add(new Cliente { IdUsuario = user.IdUsuario });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(CreateResponse(user, role.Nombre));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Correo.Trim().ToLowerInvariant();
        var user = await _db.Usuarios.SingleOrDefaultAsync(x => x.Correo == email, cancellationToken);
        if (user is null || user.Estado != EstadoRegistro.ACTIVO)
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var check = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Contrasena);
        if (check == PasswordVerificationResult.Failed)
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var roleName = await _db.Roles.Where(x => x.IdRol == user.IdRol).Select(x => x.Nombre).SingleAsync(cancellationToken);
        return Ok(CreateResponse(user, roleName));
    }

    private AuthResponse CreateResponse(Usuario user, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, user.Correo),
            new Claim(ClaimTypes.Role, role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(_config.GetValue<int?>("Jwt:ExpirationHours") ?? 6);
        var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims,
            expires: expires, signingCredentials: credentials);
        return new AuthResponse(user.IdUsuario, $"{user.Nombres} {user.Apellidos}", role,
            new JwtSecurityTokenHandler().WriteToken(token));
    }
}
