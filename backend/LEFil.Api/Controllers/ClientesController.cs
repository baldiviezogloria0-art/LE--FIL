using System.Security.Claims;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

public sealed class ClientesController : AdminCrudController<Cliente>
{
    public ClientesController(LeFilDbContext db) : base(db)
    {
    }


    [HttpGet("mi-perfil")]
    [AllowAnonymous]
    public async Task<IActionResult> MyProfile(CancellationToken cancellationToken)
    {
        var customer = await GetCurrentCustomer(cancellationToken);
        if (customer is null) return Unauthorized();
        var user = await Db.Usuarios.AsNoTracking().SingleAsync(x => x.IdUsuario == customer.IdUsuario, cancellationToken);
        return Ok(new
        {
            customer.IdCliente, user.Nombres, user.Apellidos, user.Correo, user.Telefono,
            customer.DocumentoIdentidad, customer.FechaNacimiento, customer.Observaciones
        });
    }

    [HttpPut("mi-perfil")]
    [AllowAnonymous]
    public async Task<IActionResult> UpdateMyProfile(ActualizarPerfilRequest request, CancellationToken cancellationToken)
    {
        var customer = await GetCurrentCustomer(cancellationToken);
        if (customer is null) return Unauthorized();
        var user = await Db.Usuarios.SingleAsync(x => x.IdUsuario == customer.IdUsuario, cancellationToken);
        user.Nombres = request.Nombres.Trim();
        user.Apellidos = request.Apellidos.Trim();
        user.Telefono = request.Telefono?.Trim();
        customer.DocumentoIdentidad = request.DocumentoIdentidad?.Trim();
        customer.FechaNacimiento = request.FechaNacimiento;
        customer.Observaciones = request.Observaciones?.Trim();
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "El documento de identidad ya está registrado." }); }
        return NoContent();
    }

    [HttpGet("mi-perfil/direcciones")]
    [AllowAnonymous]
    public async Task<IActionResult> MyAddresses(CancellationToken cancellationToken)
    {
        var customer = await GetCurrentCustomer(cancellationToken);
        if (customer is null) return Unauthorized();
        return Ok(await Db.DireccionClientes.AsNoTracking().Where(x => x.IdCliente == customer.IdCliente)
            .OrderByDescending(x => x.EsPrincipal).ToListAsync(cancellationToken));
    }

    [HttpPost("mi-perfil/direcciones")]
    [AllowAnonymous]
    public async Task<IActionResult> AddAddress(DireccionRequest request, CancellationToken cancellationToken)
    {
        var customer = await GetCurrentCustomer(cancellationToken);
        if (customer is null) return Unauthorized();
        var address = new DireccionCliente
        {
            IdCliente = customer.IdCliente,
            Alias = request.Alias?.Trim(),
            Departamento = request.Departamento.Trim(),
            Ciudad = request.Ciudad.Trim(),
            Zona = request.Zona?.Trim(),
            Direccion = request.Direccion.Trim(),
            Referencia = request.Referencia?.Trim(),
            EsPrincipal = (byte)(request.EsPrincipal || !await Db.DireccionClientes.AnyAsync(x => x.IdCliente == customer.IdCliente, cancellationToken) ? 1 : 0)
        };
        if (address.EsPrincipal != 0)
            await Db.DireccionClientes.Where(x => x.IdCliente == customer.IdCliente).ExecuteUpdateAsync(set => set.SetProperty(x => x.EsPrincipal, (byte)0), cancellationToken);
        Db.DireccionClientes.Add(address);
        await Db.SaveChangesAsync(cancellationToken);
        return Created($"/api/clientes/mi-perfil/direcciones/{address.IdDireccion}", address);
    }

    [HttpPut("mi-perfil/direcciones/{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> UpdateAddress(int id, DireccionRequest request, CancellationToken cancellationToken)
    {
        var customer = await GetCurrentCustomer(cancellationToken);
        if (customer is null) return Unauthorized();
        var address = await Db.DireccionClientes.SingleOrDefaultAsync(x => x.IdDireccion == id && x.IdCliente == customer.IdCliente, cancellationToken);
        if (address is null) return NotFound();
        if (request.EsPrincipal)
            await Db.DireccionClientes.Where(x => x.IdCliente == customer.IdCliente && x.IdDireccion != id)
                .ExecuteUpdateAsync(set => set.SetProperty(x => x.EsPrincipal, (byte)0), cancellationToken);
        address.Alias = request.Alias?.Trim();
        address.Departamento = request.Departamento.Trim();
        address.Ciudad = request.Ciudad.Trim();
        address.Zona = request.Zona?.Trim();
        address.Direccion = request.Direccion.Trim();
        address.Referencia = request.Referencia?.Trim();
        address.EsPrincipal = request.EsPrincipal ? (byte)1 : (byte)0;
        await Db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("mi-perfil/direcciones/{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteAddress(int id, CancellationToken cancellationToken)
    {
        var customer = await GetCurrentCustomer(cancellationToken);
        if (customer is null) return Unauthorized();
        var address = await Db.DireccionClientes.SingleOrDefaultAsync(x => x.IdDireccion == id && x.IdCliente == customer.IdCliente, cancellationToken);
        if (address is null) return NotFound();
        Db.DireccionClientes.Remove(address);
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se puede eliminar una dirección que ya usa un envío." }); }
        return NoContent();
    }

    private async Task<Cliente?> GetCurrentCustomer(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || !User.IsInRole("CLIENTE")) return null;
        return await Db.Clientes.SingleOrDefaultAsync(x => x.IdUsuario == userId, cancellationToken);
    }
}
