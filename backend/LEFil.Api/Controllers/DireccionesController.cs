using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/clientes/mis-direcciones")]
[Authorize]
public class MisDireccionesController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public MisDireccionesController(LeFilDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente == null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente." });
        }

        var direcciones = await _db.DireccionesCliente.AsNoTracking()
            .Where(x => x.IdCliente == cliente.IdCliente)
            .OrderByDescending(x => x.EsPrincipal)
            .ThenBy(x => x.IdDireccion)
            .ToListAsync(cancellationToken);

        return Ok(direcciones);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DireccionClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente == null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente." });
        }

        var ciudadExiste = await _db.Ciudades.AnyAsync(x => x.IdCiudad == request.IdCiudad, cancellationToken);
        if (!ciudadExiste)
        {
            return BadRequest(new { mensaje = "La ciudad seleccionada no existe." });
        }

        if (request.EsPrincipal)
        {
            await QuitarPrincipalActualAsync(cliente.IdCliente, cancellationToken);
        }

        var direccion = new DireccionCliente
        {
            IdCliente = cliente.IdCliente,
            IdCiudad = request.IdCiudad,
            Alias = string.IsNullOrWhiteSpace(request.Alias) ? null : request.Alias.Trim(),
            Zona = string.IsNullOrWhiteSpace(request.Zona) ? null : request.Zona.Trim(),
            Direccion = request.Direccion.Trim(),
            Referencia = string.IsNullOrWhiteSpace(request.Referencia) ? null : request.Referencia.Trim(),
            EsPrincipal = request.EsPrincipal
        };

        _db.DireccionesCliente.Add(direccion);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo registrar la dirección." });
        }

        return CreatedAtAction(nameof(GetMine), new { id = direccion.IdDireccion }, direccion);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, DireccionClienteRequest request, CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente == null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente." });
        }

        var direccion = await _db.DireccionesCliente.SingleOrDefaultAsync(x => x.IdDireccion == id && x.IdCliente == cliente.IdCliente, cancellationToken);
        if (direccion == null)
        {
            return NotFound(new { mensaje = "No se encontró la dirección." });
        }

        var ciudadExiste = await _db.Ciudades.AnyAsync(x => x.IdCiudad == request.IdCiudad, cancellationToken);
        if (!ciudadExiste)
        {
            return BadRequest(new { mensaje = "La ciudad seleccionada no existe." });
        }

        if (request.EsPrincipal)
        {
            await QuitarPrincipalActualAsync(cliente.IdCliente, cancellationToken);
        }

        direccion.IdCiudad = request.IdCiudad;
        direccion.Alias = string.IsNullOrWhiteSpace(request.Alias) ? null : request.Alias.Trim();
        direccion.Zona = string.IsNullOrWhiteSpace(request.Zona) ? null : request.Zona.Trim();
        direccion.Direccion = request.Direccion.Trim();
        direccion.Referencia = string.IsNullOrWhiteSpace(request.Referencia) ? null : request.Referencia.Trim();
        direccion.EsPrincipal = request.EsPrincipal;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar la dirección." });
        }

        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente == null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente." });
        }

        var direccion = await _db.DireccionesCliente.SingleOrDefaultAsync(x => x.IdDireccion == id && x.IdCliente == cliente.IdCliente, cancellationToken);
        if (direccion == null)
        {
            return NotFound(new { mensaje = "No se encontró la dirección." });
        }

        _db.DireccionesCliente.Remove(direccion);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se puede eliminar la dirección porque tiene envíos u otros registros asociados." });
        }

        return NoContent();
    }

    private async Task<Cliente?> ObtenerClienteActualAsync(CancellationToken cancellationToken)
    {
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        if (idUsuario == null)
        {
            return null;
        }

        return await _db.Clientes.SingleOrDefaultAsync(x => x.IdUsuario == idUsuario.Value, cancellationToken);
    }

    private async Task QuitarPrincipalActualAsync(long idCliente, CancellationToken cancellationToken)
    {
        var direccionesPrincipales = await _db.DireccionesCliente
            .Where(x => x.IdCliente == idCliente && x.EsPrincipal)
            .ToListAsync(cancellationToken);

        foreach (var direccion in direccionesPrincipales)
        {
            direccion.EsPrincipal = false;
        }
    }
}

[ApiController]
[Route("api/admin/direcciones")]
[Authorize]
[RequierePermiso("usuarios.gestionar")]
public class DireccionesAdminController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public DireccionesAdminController(LeFilDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var direcciones = await _db.DireccionesCliente.AsNoTracking()
            .OrderByDescending(x => x.IdDireccion)
            .Take(200)
            .ToListAsync(cancellationToken);

        return Ok(direcciones);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var direccion = await _db.DireccionesCliente.AsNoTracking().SingleOrDefaultAsync(x => x.IdDireccion == id, cancellationToken);
        if (direccion == null)
        {
            return NotFound(new { mensaje = "No se encontró la dirección." });
        }

        return Ok(direccion);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DireccionClienteAdminRequest request, CancellationToken cancellationToken)
    {
        var clienteExiste = await _db.Clientes.AnyAsync(x => x.IdCliente == request.IdCliente, cancellationToken);
        if (!clienteExiste)
        {
            return BadRequest(new { mensaje = "El cliente seleccionado no existe." });
        }

        var ciudadExiste = await _db.Ciudades.AnyAsync(x => x.IdCiudad == request.IdCiudad, cancellationToken);
        if (!ciudadExiste)
        {
            return BadRequest(new { mensaje = "La ciudad seleccionada no existe." });
        }

        if (request.EsPrincipal)
        {
            await QuitarPrincipalActualAsync(request.IdCliente, cancellationToken);
        }

        var direccion = new DireccionCliente
        {
            IdCliente = request.IdCliente,
            IdCiudad = request.IdCiudad,
            Alias = string.IsNullOrWhiteSpace(request.Alias) ? null : request.Alias.Trim(),
            Zona = string.IsNullOrWhiteSpace(request.Zona) ? null : request.Zona.Trim(),
            Direccion = request.Direccion.Trim(),
            Referencia = string.IsNullOrWhiteSpace(request.Referencia) ? null : request.Referencia.Trim(),
            EsPrincipal = request.EsPrincipal
        };

        _db.DireccionesCliente.Add(direccion);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo registrar la dirección." });
        }

        return CreatedAtAction(nameof(GetById), new { id = direccion.IdDireccion }, direccion);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, DireccionClienteAdminRequest request, CancellationToken cancellationToken)
    {
        var direccion = await _db.DireccionesCliente.SingleOrDefaultAsync(x => x.IdDireccion == id, cancellationToken);
        if (direccion == null)
        {
            return NotFound(new { mensaje = "No se encontró la dirección." });
        }

        var clienteExiste = await _db.Clientes.AnyAsync(x => x.IdCliente == request.IdCliente, cancellationToken);
        if (!clienteExiste)
        {
            return BadRequest(new { mensaje = "El cliente seleccionado no existe." });
        }

        var ciudadExiste = await _db.Ciudades.AnyAsync(x => x.IdCiudad == request.IdCiudad, cancellationToken);
        if (!ciudadExiste)
        {
            return BadRequest(new { mensaje = "La ciudad seleccionada no existe." });
        }

        if (request.EsPrincipal)
        {
            await QuitarPrincipalActualAsync(request.IdCliente, cancellationToken);
        }

        direccion.IdCliente = request.IdCliente;
        direccion.IdCiudad = request.IdCiudad;
        direccion.Alias = string.IsNullOrWhiteSpace(request.Alias) ? null : request.Alias.Trim();
        direccion.Zona = string.IsNullOrWhiteSpace(request.Zona) ? null : request.Zona.Trim();
        direccion.Direccion = request.Direccion.Trim();
        direccion.Referencia = string.IsNullOrWhiteSpace(request.Referencia) ? null : request.Referencia.Trim();
        direccion.EsPrincipal = request.EsPrincipal;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar la dirección." });
        }

        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var direccion = await _db.DireccionesCliente.SingleOrDefaultAsync(x => x.IdDireccion == id, cancellationToken);
        if (direccion == null)
        {
            return NotFound(new { mensaje = "No se encontró la dirección." });
        }

        _db.DireccionesCliente.Remove(direccion);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se puede eliminar la dirección porque tiene envíos u otros registros asociados." });
        }

        return NoContent();
    }

    private async Task QuitarPrincipalActualAsync(long idCliente, CancellationToken cancellationToken)
    {
        var direccionesPrincipales = await _db.DireccionesCliente
            .Where(x => x.IdCliente == idCliente && x.EsPrincipal)
            .ToListAsync(cancellationToken);

        foreach (var direccion in direccionesPrincipales)
        {
            direccion.EsPrincipal = false;
        }
    }
}
