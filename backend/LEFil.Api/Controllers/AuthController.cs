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
    private readonly IConfiguration _configuration;

    public AuthController(LeFilDbContext db, IPasswordHasher<Usuario> passwordHasher, IConfiguration configuration)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    // Crea una cuenta nueva para un cliente.
    [HttpPost("registro")]
    public async Task<ActionResult<AuthResponse>> Register(RegistroRequest request)
    {
        var email = request.Correo.Trim().ToLowerInvariant();
        if (await _db.Usuarios.AnyAsync(x => x.Correo == email))
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo." });

        var role = await _db.Rols.SingleOrDefaultAsync(x => x.Nombre == "CLIENTE");
        if (role == null) return Problem("No se encontró el rol CLIENTE.", statusCode: 500);

        var user = new Usuario
        {
            IdRol = role.IdRol,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Correo = email,
            Telefono = request.Telefono?.Trim(),
            Estado = "ACTIVO",
            FechaRegistro = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Contrasena);
        _db.Usuarios.Add(user);
        await _db.SaveChangesAsync();

        var customer = new Cliente { IdUsuario = user.IdUsuario };
        _db.Clientes.Add(customer);
        await _db.SaveChangesAsync();

        return Ok(CreateResponse(user, customer.IdCliente, role.Nombre));
    }

    // Revisa el correo y la contraseña, y devuelve los datos de la cuenta.
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Correo.Trim().ToLowerInvariant();
        var user = await _db.Usuarios.SingleOrDefaultAsync(x => x.Correo == email);
        if (user == null || user.Estado != "ACTIVO")
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Contrasena);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        var role = await _db.Rols.Where(x => x.IdRol == user.IdRol).Select(x => x.Nombre).SingleAsync();
        var customerId = await _db.Clientes.Where(x => x.IdUsuario == user.IdUsuario)
            .Select(x => (int?)x.IdCliente).SingleOrDefaultAsync();
        return Ok(CreateResponse(user, customerId, role));
    }

    // El token permite que la API reconozca al usuario en otras rutas.
    private AuthResponse CreateResponse(Usuario user, int? customerId, string role)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, user.Correo),
            new Claim(ClaimTypes.Role, role)
        };

        var keyText = _configuration["Jwt:Key"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(_configuration.GetValue<int?>("Jwt:ExpirationHours") ?? 6);
        var jwt = new JwtSecurityToken(
            _configuration["Jwt:Issuer"], _configuration["Jwt:Audience"], claims,
            expires: expires, signingCredentials: credentials);
        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        return new AuthResponse
        {
            IdUsuario = user.IdUsuario,
            IdCliente = customerId,
            Nombre = user.Nombres + " " + user.Apellidos,
            Correo = user.Correo,
            Rol = role,
            Token = token
        };
    }
}
