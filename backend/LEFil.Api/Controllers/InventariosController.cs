using System.Security.Claims;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/inventarios")]
[Authorize(Roles = "ADMINISTRADOR,VENDEDOR")]
public sealed class InventariosController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public InventariosController(LeFilDbContext db)
    {
        _db = db;
    }


    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _db.Inventarios.AsNoTracking().OrderBy(x => x.IdUbicacion).ThenBy(x => x.IdVariante).Take(500).ToListAsync(cancellationToken));

    [HttpPost("ajustes")]
    public async Task<IActionResult> Adjust(AjusteInventarioRequest request, CancellationToken cancellationToken)
    {
        if (!new[] { "ENTRADA", "SALIDA", "AJUSTE" }.Contains(request.Tipo))
            return BadRequest(new { mensaje = "Tipo debe ser ENTRADA, SALIDA o AJUSTE." });
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var inventory = await _db.Inventarios.SingleOrDefaultAsync(x => x.IdVariante == request.IdVariante && x.IdUbicacion == request.IdUbicacion, cancellationToken);
        if (inventory is null) return NotFound(new { mensaje = "No existe inventario para esa variante y ubicación." });
        var before = inventory.Stock;
        var after = request.Tipo switch
        {
            "ENTRADA" => before + request.Cantidad,
            "SALIDA" => before - request.Cantidad,
            _ => request.Cantidad
        };
        if (after < 0) return Conflict(new { mensaje = "El ajuste dejaría el stock por debajo de cero." });
        inventory.Stock = after;
        inventory.FechaActualizacion = DateTime.UtcNow;
        var movement = new MovimientoInventario
        {
            IdVariante = request.IdVariante,
            IdUbicacion = request.IdUbicacion,
            IdUsuario = userId,
            Tipo = request.Tipo,
            Cantidad = request.Tipo == "AJUSTE" ? Math.Abs(after - before) : request.Cantidad,
            Motivo = request.Motivo,
            FechaMovimiento = DateTime.UtcNow
        };
        _db.MovimientoInventarios.Add(movement);
        await _db.SaveChangesAsync(cancellationToken);
        _db.KardexInventarios.Add(new KardexInventario
        {
            IdMovimiento = movement.IdMovimiento,
            StockAnterior = before,
            StockPosterior = after,
            ReferenciaTipo = "MANUAL",
            ReferenciaId = movement.IdMovimiento,
            FechaRegistro = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { inventario = inventory, movimiento = movement });
    }
}
