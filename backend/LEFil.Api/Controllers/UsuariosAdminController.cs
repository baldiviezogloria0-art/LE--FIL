using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/admin/usuarios")]
[Authorize]
[RequierePermiso("usuarios.gestionar")]
public class UsuariosAdminController : ControllerBase
{
    private readonly LeFilDbContext _db;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuariosAdminController(LeFilDbContext db, IPasswordHasher<Usuario> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var usuarios = await (from u in _db.Usuarios.AsNoTracking()
                              join r in _db.Roles.AsNoTracking() on u.IdRol equals r.IdRol
                              orderby u.Nombres, u.Apellidos
                              select new
                              {
                                  u.IdUsuario,
                                  u.Nombres,
                                  u.Apellidos,
                                  u.Correo,
                                  u.Telefono,
                                  u.Estado,
                                  u.IdRol,
                                  Rol = r.Nombre,
                                  u.FechaRegistro
                              }).Take(200).ToListAsync(cancellationToken);

        return Ok(usuarios);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var usuario = await (from u in _db.Usuarios.AsNoTracking()
                             join r in _db.Roles.AsNoTracking() on u.IdRol equals r.IdRol
                             where u.IdUsuario == id
                             select new
                             {
                                 u.IdUsuario,
                                 u.Nombres,
                                 u.Apellidos,
                                 u.Correo,
                                 u.Telefono,
                                 u.Estado,
                                 u.IdRol,
                                 Rol = r.Nombre,
                                 u.FechaRegistro
                             }).SingleOrDefaultAsync(cancellationToken);

        if (usuario == null)
        {
            return NotFound(new { mensaje = "No se encontró el usuario." });
        }

        return Ok(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CrearUsuarioAdminRequest request, CancellationToken cancellationToken)
    {
        var correo = request.Correo.Trim().ToLowerInvariant();
        var mensajeContrasena = ValidarContrasena(request.Contrasena);
        if (mensajeContrasena != null)
        {
            return BadRequest(new { mensaje = mensajeContrasena });
        }

        var correoExiste = await _db.Usuarios.AnyAsync(x => x.Correo == correo, cancellationToken);
        if (correoExiste)
        {
            return Conflict(new { mensaje = "Ya existe un usuario con ese correo." });
        }

        var rol = await _db.Roles.SingleOrDefaultAsync(x => x.IdRol == request.IdRol, cancellationToken);
        if (rol == null)
        {
            return BadRequest(new { mensaje = "El rol seleccionado no existe." });
        }

        if (rol.Estado != EstadoRegistro.ACTIVO)
        {
            return BadRequest(new { mensaje = "El rol seleccionado está inactivo." });
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var usuario = new Usuario
        {
            IdRol = rol.IdRol,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Correo = correo,
            Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim(),
            Estado = EstadoRegistro.ACTIVO,
            FechaRegistro = DateTime.UtcNow
        };

        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, request.Contrasena);
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(cancellationToken);

        // Si el usuario es cliente, se crea su registro de cliente.
        if (rol.Nombre == "CLIENTE")
        {
            var cliente = new Cliente
            {
                IdUsuario = usuario.IdUsuario
            };
            _db.Clientes.Add(cliente);
            await _db.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = usuario.IdUsuario }, new
        {
            usuario.IdUsuario,
            usuario.Nombres,
            usuario.Apellidos,
            usuario.Correo,
            usuario.Telefono,
            usuario.Estado,
            usuario.IdRol,
            Rol = rol.Nombre,
            usuario.FechaRegistro
        });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, ActualizarUsuarioAdminRequest request, CancellationToken cancellationToken)
    {
        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == id, cancellationToken);
        if (usuario == null)
        {
            return NotFound(new { mensaje = "No se encontró el usuario." });
        }

        var correo = request.Correo.Trim().ToLowerInvariant();
        var correoDuplicado = await _db.Usuarios.AnyAsync(x => x.Correo == correo && x.IdUsuario != id, cancellationToken);
        if (correoDuplicado)
        {
            return Conflict(new { mensaje = "Ya existe otro usuario con ese correo." });
        }

        usuario.Nombres = request.Nombres.Trim();
        usuario.Apellidos = request.Apellidos.Trim();
        usuario.Correo = correo;
        usuario.Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim();

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar el usuario." });
        }

        return NoContent();
    }

    [HttpPut("{id:long}/rol")]
    public async Task<IActionResult> CambiarRol(long id, CambiarRolUsuarioRequest request, CancellationToken cancellationToken)
    {
        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == id, cancellationToken);
        if (usuario == null)
        {
            return NotFound(new { mensaje = "No se encontró el usuario." });
        }

        var rolNuevo = await _db.Roles.SingleOrDefaultAsync(x => x.IdRol == request.IdRol, cancellationToken);
        if (rolNuevo == null)
        {
            return BadRequest(new { mensaje = "El rol seleccionado no existe." });
        }

        if (rolNuevo.Estado != EstadoRegistro.ACTIVO)
        {
            return BadRequest(new { mensaje = "El rol seleccionado está inactivo." });
        }

        var rolActual = await _db.Roles.SingleOrDefaultAsync(x => x.IdRol == usuario.IdRol, cancellationToken);
        if (rolActual != null && rolActual.Nombre == "ADMINISTRADOR" && rolNuevo.Nombre != "ADMINISTRADOR")
        {
            var esUltimoAdminActivo = await EsUltimoAdministradorActivoAsync(usuario.IdUsuario, cancellationToken);
            if (esUltimoAdminActivo)
            {
                return Conflict(new { mensaje = "No se puede cambiar el rol del último administrador activo." });
            }
        }

        usuario.IdRol = rolNuevo.IdRol;
        await _db.SaveChangesAsync(cancellationToken);

        // Si el nuevo rol es CLIENTE y no tiene registro de cliente, se crea.
        if (rolNuevo.Nombre == "CLIENTE")
        {
            var tieneCliente = await _db.Clientes.AnyAsync(x => x.IdUsuario == usuario.IdUsuario, cancellationToken);
            if (!tieneCliente)
            {
                _db.Clientes.Add(new Cliente { IdUsuario = usuario.IdUsuario });
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        return NoContent();
    }

    [HttpPut("{id:long}/estado")]
    public async Task<IActionResult> CambiarEstado(long id, CambiarEstadoUsuarioRequest request, CancellationToken cancellationToken)
    {
        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == id, cancellationToken);
        if (usuario == null)
        {
            return NotFound(new { mensaje = "No se encontró el usuario." });
        }

        if (request.Estado != EstadoRegistro.ACTIVO && request.Estado != EstadoRegistro.INACTIVO)
        {
            return BadRequest(new { mensaje = "El estado indicado no es válido." });
        }

        if (request.Estado == EstadoRegistro.INACTIVO)
        {
            var rolActual = await _db.Roles.SingleOrDefaultAsync(x => x.IdRol == usuario.IdRol, cancellationToken);
            if (rolActual != null && rolActual.Nombre == "ADMINISTRADOR")
            {
                var esUltimoAdminActivo = await EsUltimoAdministradorActivoAsync(usuario.IdUsuario, cancellationToken);
                if (esUltimoAdminActivo)
                {
                    return Conflict(new { mensaje = "No se puede desactivar al último administrador activo." });
                }
            }
        }

        usuario.Estado = request.Estado;
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<bool> EsUltimoAdministradorActivoAsync(long idUsuario, CancellationToken cancellationToken)
    {
        var cantidadAdminsActivos = await (from u in _db.Usuarios
                                           join r in _db.Roles on u.IdRol equals r.IdRol
                                           where r.Nombre == "ADMINISTRADOR" && u.Estado == EstadoRegistro.ACTIVO
                                           select u.IdUsuario).CountAsync(cancellationToken);

        if (cantidadAdminsActivos == 0)
        {
            return false;
        }

        var usuarioEsAdminActivo = await (from u in _db.Usuarios
                                          join r in _db.Roles on u.IdRol equals r.IdRol
                                          where u.IdUsuario == idUsuario
                                                && r.Nombre == "ADMINISTRADOR"
                                                && u.Estado == EstadoRegistro.ACTIVO
                                          select u.IdUsuario).AnyAsync(cancellationToken);

        return usuarioEsAdminActivo && cantidadAdminsActivos == 1;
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
