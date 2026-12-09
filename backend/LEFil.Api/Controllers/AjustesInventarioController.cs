using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/inventarios/ajustes")]
[Authorize]
public class AjustesInventarioController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public AjustesInventarioController(LeFilDbContext db) => _db = db;

    [HttpPost]
    [RequierePermiso("inventario.ajustar")]
    public async Task<IActionResult> Ajustar(AjusteInventarioRequest request, CancellationToken cancellationToken)
    {
        if (request.Cantidad < 1) return BadRequest(new { mensaje = "La cantidad debe ser mayor que cero." });
        if (!long.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId)) return Unauthorized();

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var stock = await _db.Inventarios.SingleOrDefaultAsync(x => x.IdVariante == request.IdVariante && x.IdUbicacion == request.IdUbicacion, cancellationToken);
        if (stock is null && request.Tipo == TipoMovimiento.SALIDA)
            return Conflict(new { mensaje = "No hay stock registrado para hacer una salida." });

        var before = stock?.Stock ?? 0;
        var after = request.Tipo switch
        {
            TipoMovimiento.ENTRADA => before + request.Cantidad,
            TipoMovimiento.SALIDA => before - request.Cantidad,
            TipoMovimiento.AJUSTE => request.Cantidad,
            _ => before
        };
        if (after < 0) return Conflict(new { mensaje = "No hay suficiente stock para esa salida." });

        if (stock is null)
        {
            stock = new Inventario { IdVariante = request.IdVariante, IdUbicacion = request.IdUbicacion, Stock = after, FechaActualizacion = DateTime.UtcNow };
            _db.Inventarios.Add(stock);
        }
        else
        {
            stock.Stock = after;
            stock.FechaActualizacion = DateTime.UtcNow;
        }

        var movement = new MovimientoInventario
        {
            IdVariante = request.IdVariante,
            IdUbicacion = request.IdUbicacion,
            IdUsuario = userId,
            Tipo = request.Tipo,
            Cantidad = request.Cantidad,
            Motivo = request.Motivo?.Trim(),
            FechaMovimiento = DateTime.UtcNow
        };
        _db.MovimientosInventario.Add(movement);
        await _db.SaveChangesAsync(cancellationToken);
        _db.KardexInventario.Add(new KardexInventario
        {
            IdMovimiento = movement.IdMovimiento,
            StockAnterior = before,
            StockPosterior = after,
            FechaRegistro = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { stock = after, mensaje = "El inventario se actualizó y quedó registrado." });
    }
}
