using System.Data;
using System.Security.Claims;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/compras")]
[Authorize(Roles = "ADMINISTRADOR,VENDEDOR")]
public sealed class ComprasController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public ComprasController(LeFilDbContext db)
    {
        _db = db;
    }


    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _db.Compras.AsNoTracking().OrderByDescending(x => x.FechaCompra).Take(200).ToListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var purchase = await _db.Compras.AsNoTracking().SingleOrDefaultAsync(x => x.IdCompra == id, cancellationToken);
        if (purchase is null) return NotFound();
        var lines = await _db.DetalleCompras.AsNoTracking().Where(x => x.IdCompra == id).ToListAsync(cancellationToken);
        return Ok(new { compra = purchase, lineas = lines });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CrearCompraRequest request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        var lines = request.Lineas.GroupBy(x => new { x.IdVariante, x.CostoUnitario })
            .Select(x => new { x.Key.IdVariante, x.Key.CostoUnitario, Cantidad = x.Sum(y => y.Cantidad) }).ToList();
        foreach (var line in lines)
            if (!await _db.VarianteProductos.AnyAsync(x => x.IdVariante == line.IdVariante, cancellationToken))
                return BadRequest(new { mensaje = $"No existe la variante {line.IdVariante}." });

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var total = lines.Sum(x => x.CostoUnitario * x.Cantidad);
        var purchase = new Compra
        {
            IdProveedor = request.IdProveedor,
            IdUsuario = userId,
            FechaCompra = DateTime.UtcNow,
            NumeroComprobante = request.NumeroComprobante,
            Total = total,
            Estado = "PENDIENTE"
        };
        _db.Compras.Add(purchase);
        await _db.SaveChangesAsync(cancellationToken);
        foreach (var line in lines)
            _db.DetalleCompras.Add(new DetalleCompra
            {
                IdCompra = purchase.IdCompra,
                IdVariante = line.IdVariante,
                Cantidad = line.Cantidad,
                CostoUnitario = line.CostoUnitario
            });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Created($"/api/compras/{purchase.IdCompra}", new { compra = purchase, lineas = lines });
    }

    [HttpPost("{id:int}/recibir")]
    public async Task<IActionResult> Receive(int id, [FromQuery] int idUbicacion, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        if (idUbicacion < 1 || !await _db.Ubicacions.AnyAsync(x => x.IdUbicacion == idUbicacion, cancellationToken))
            return BadRequest(new { mensaje = "Indica una ubicación existente." });
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var purchase = await _db.Compras.SingleOrDefaultAsync(x => x.IdCompra == id, cancellationToken);
        if (purchase is null) return NotFound();
        if (purchase.Estado != "PENDIENTE")
            return Conflict(new { mensaje = "Solo se pueden recibir compras pendientes." });
        if (await _db.ControlOperacionInventarios.AnyAsync(x => x.TipoOperacion == "COMPRA" && x.IdReferencia == id, cancellationToken))
            return Conflict(new { mensaje = "La recepción de esta compra ya fue procesada." });
        var details = await _db.DetalleCompras.Where(x => x.IdCompra == id).ToListAsync(cancellationToken);
        if (details.Count == 0) return Conflict(new { mensaje = "La compra no tiene líneas." });

        foreach (var detail in details)
        {
            var inventory = await _db.Inventarios.SingleOrDefaultAsync(
                x => x.IdVariante == detail.IdVariante && x.IdUbicacion == idUbicacion, cancellationToken);
            if (inventory is null)
            {
                inventory = new Inventario
                {
                    IdVariante = detail.IdVariante, IdUbicacion = idUbicacion,
                    Stock = 0, StockMinimo = 0, FechaActualizacion = DateTime.UtcNow
                };
                _db.Inventarios.Add(inventory);
                await _db.SaveChangesAsync(cancellationToken);
            }
            var before = inventory.Stock;
            inventory.Stock += detail.Cantidad;
            inventory.FechaActualizacion = DateTime.UtcNow;
            var movement = new MovimientoInventario
            {
                IdVariante = detail.IdVariante, IdUbicacion = idUbicacion, IdUsuario = userId,
                Tipo = "ENTRADA", Cantidad = detail.Cantidad,
                Motivo = $"Recepción de compra #{id}", FechaMovimiento = DateTime.UtcNow
            };
            _db.MovimientoInventarios.Add(movement);
            await _db.SaveChangesAsync(cancellationToken);
            _db.KardexInventarios.Add(new KardexInventario
            {
                IdMovimiento = movement.IdMovimiento, StockAnterior = before, StockPosterior = inventory.Stock,
                ReferenciaTipo = "COMPRA", ReferenciaId = id, FechaRegistro = DateTime.UtcNow
            });
        }
        purchase.Estado = "RECIBIDA";
        _db.ControlOperacionInventarios.Add(new ControlOperacionInventario
        {
            TipoOperacion = "COMPRA", IdReferencia = id, IdUbicacion = idUbicacion,
            IdUsuario = userId, FechaProcesamiento = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { mensaje = "Compra recibida; inventario actualizado.", compra = purchase });
    }
}
