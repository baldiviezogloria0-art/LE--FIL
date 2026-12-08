using System.Security.Claims;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "ADMINISTRADOR")]
public sealed class UsuariosController : ControllerBase
{
    private readonly LeFilDbContext _db;
    private readonly IPasswordHasher<Usuario> _hasher;

    public UsuariosController(LeFilDbContext db, IPasswordHasher<Usuario> hasher)
    {
        _db = db;
        _hasher = hasher;
    }


    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _db.Usuarios.AsNoTracking().Join(_db.Rols.AsNoTracking(), u => u.IdRol, r => r.IdRol,
            (u, r) => new { u.IdUsuario, u.Nombres, u.Apellidos, u.Correo, u.Telefono, u.Estado, u.FechaRegistro, Rol = r.Nombre })
            .OrderBy(x => x.Apellidos).Take(300).ToListAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CrearUsuarioRequest request, CancellationToken cancellationToken)
    {
        var roleName = request.Rol.Trim().ToUpperInvariant();
        if (roleName is not ("ADMINISTRADOR" or "VENDEDOR"))
            return BadRequest(new { mensaje = "Desde aquí solo se crean cuentas de ADMINISTRADOR o VENDEDOR. Los clientes usan /api/auth/registro." });
        var email = request.Correo.Trim().ToLowerInvariant();
        if (await _db.Usuarios.AnyAsync(x => x.Correo == email, cancellationToken))
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo." });
        var role = await _db.Rols.SingleOrDefaultAsync(x => x.Nombre == roleName, cancellationToken);
        if (role is null) return Problem("No se encontró el rol solicitado.", statusCode: 500);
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
        user.PasswordHash = _hasher.HashPassword(user, request.Contrasena);
        _db.Usuarios.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        return Created($"/api/usuarios/{user.IdUsuario}", new
        {
            user.IdUsuario, user.Nombres, user.Apellidos, user.Correo, user.Telefono,
            user.Estado, Rol = role.Nombre
        });
    }

    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> ChangeState(int id, CambiarEstadoUsuarioRequest request, CancellationToken cancellationToken)
    {
        var state = request.Estado.Trim().ToUpperInvariant();
        if (state is not ("ACTIVO" or "INACTIVO")) return BadRequest(new { mensaje = "Estado debe ser ACTIVO o INACTIVO." });
        var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : 0;
        if (id == currentUserId && state == "INACTIVO")
            return Conflict(new { mensaje = "No puedes desactivar tu propia cuenta." });
        var user = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == id, cancellationToken);
        if (user is null) return NotFound();
        user.Estado = state;
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
