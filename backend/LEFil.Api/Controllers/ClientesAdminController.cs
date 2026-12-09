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
[Route("api/admin/clientes")]
[Authorize]
[RequierePermiso("usuarios.gestionar")]
public class ClientesAdminController : ControllerBase
{
    private readonly LeFilDbContext _db;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public ClientesAdminController(LeFilDbContext db, IPasswordHasher<Usuario> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var clientes = await (from c in _db.Clientes.AsNoTracking()
                              join u in _db.Usuarios.AsNoTracking() on c.IdUsuario equals u.IdUsuario
                              orderby u.Nombres, u.Apellidos
                              select new
                              {
                                  c.IdCliente,
                                  c.IdUsuario,
                                  u.Nombres,
                                  u.Apellidos,
                                  u.Correo,
                                  u.Telefono,
                                  u.Estado,
                                  c.DocumentoIdentidad,
                                  c.FechaNacimiento,
                                  c.Observaciones
                              }).Take(200).ToListAsync(cancellationToken);

        return Ok(clientes);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var cliente = await (from c in _db.Clientes.AsNoTracking()
                             join u in _db.Usuarios.AsNoTracking() on c.IdUsuario equals u.IdUsuario
                             where c.IdCliente == id
                             select new
                             {
                                 c.IdCliente,
                                 c.IdUsuario,
                                 u.Nombres,
                                 u.Apellidos,
                                 u.Correo,
                                 u.Telefono,
                                 u.Estado,
                                 c.DocumentoIdentidad,
                                 c.FechaNacimiento,
                                 c.Observaciones
                             }).SingleOrDefaultAsync(cancellationToken);

        if (cliente == null)
        {
            return NotFound(new { mensaje = "No se encontró el cliente." });
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CrearClienteAdminRequest request, CancellationToken cancellationToken)
    {
        var correo = request.Correo.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(request.Contrasena) || request.Contrasena.Length < 8)
        {
            return BadRequest(new { mensaje = "La contraseña debe tener al menos 8 caracteres." });
        }

        var correoExiste = await _db.Usuarios.AnyAsync(x => x.Correo == correo, cancellationToken);
        if (correoExiste)
        {
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo." });
        }

        var rolCliente = await _db.Roles.SingleOrDefaultAsync(x => x.Nombre == "CLIENTE", cancellationToken);
        if (rolCliente == null)
        {
            return Problem("Falta agregar el rol CLIENTE con el script de datos iniciales.", statusCode: 500);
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
        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, request.Contrasena);
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(cancellationToken);

        var cliente = new Cliente
        {
            IdUsuario = usuario.IdUsuario,
            DocumentoIdentidad = string.IsNullOrWhiteSpace(request.DocumentoIdentidad) ? null : request.DocumentoIdentidad.Trim(),
            FechaNacimiento = request.FechaNacimiento,
            Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim()
        };
        _db.Clientes.Add(cliente);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo registrar el cliente. Revisa los datos." });
        }

        return CreatedAtAction(nameof(GetById), new { id = cliente.IdCliente }, new
        {
            cliente.IdCliente,
            cliente.IdUsuario,
            usuario.Nombres,
            usuario.Apellidos,
            usuario.Correo,
            usuario.Telefono,
            usuario.Estado,
            cliente.DocumentoIdentidad,
            cliente.FechaNacimiento,
            cliente.Observaciones
        });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, ActualizarClienteAdminRequest request, CancellationToken cancellationToken)
    {
        var cliente = await _db.Clientes.SingleOrDefaultAsync(x => x.IdCliente == id, cancellationToken);
        if (cliente == null)
        {
            return NotFound(new { mensaje = "No se encontró el cliente." });
        }

        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == cliente.IdUsuario, cancellationToken);
        if (usuario == null)
        {
            return NotFound(new { mensaje = "No se encontró el usuario del cliente." });
        }

        usuario.Nombres = request.Nombres.Trim();
        usuario.Apellidos = request.Apellidos.Trim();
        usuario.Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim();
        cliente.DocumentoIdentidad = string.IsNullOrWhiteSpace(request.DocumentoIdentidad) ? null : request.DocumentoIdentidad.Trim();
        cliente.FechaNacimiento = request.FechaNacimiento;
        cliente.Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim();

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar el cliente. Revisa el documento de identidad." });
        }

        return NoContent();
    }

    [HttpGet("{id:long}/direcciones")]
    public async Task<IActionResult> GetDirecciones(long id, CancellationToken cancellationToken)
    {
        var clienteExiste = await _db.Clientes.AnyAsync(x => x.IdCliente == id, cancellationToken);
        if (!clienteExiste)
        {
            return NotFound(new { mensaje = "No se encontró el cliente." });
        }

        var direcciones = await _db.DireccionesCliente.AsNoTracking()
            .Where(x => x.IdCliente == id)
            .OrderByDescending(x => x.EsPrincipal)
            .ThenBy(x => x.IdDireccion)
            .ToListAsync(cancellationToken);

        return Ok(direcciones);
    }
}
