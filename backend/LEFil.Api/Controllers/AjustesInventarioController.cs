using System.Data;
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
        if (!Enum.IsDefined(request.Tipo)) return BadRequest(new { mensaje = "El tipo de movimiento no es válido." });
        if (request.Cantidad < 1) return BadRequest(new { mensaje = "La cantidad debe ser mayor que cero." });
        if (!long.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId)) return Unauthorized();
        if (!await _db.VariantesProducto.AnyAsync(x => x.IdVariante == request.IdVariante, cancellationToken))
            return BadRequest(new { mensaje = "No se encontró la variante indicada." });
        if (!await _db.Ubicaciones.AnyAsync(x => x.IdUbicacion == request.IdUbicacion && x.Estado == EstadoRegistro.ACTIVO, cancellationToken))
            return BadRequest(new { mensaje = "No se encontró la ubicación activa indicada." });

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await ReservaVigencia.MarcarVencidasAsync(_db, DateTime.UtcNow, cancellationToken);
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

        if (after < before)
        {
            var stockOtrasUbicaciones = await _db.Inventarios
                .Where(x => x.IdVariante == request.IdVariante && x.IdUbicacion != request.IdUbicacion)
                .SumAsync(x => (int?)x.Stock, cancellationToken) ?? 0;
            var stockReservado = await ReservaVigencia.DetallesComprometidos(_db, DateTime.UtcNow)
                .Where(d => d.IdVariante == request.IdVariante)
                .SumAsync(d => (int?)d.Cantidad, cancellationToken) ?? 0;
            if (stockOtrasUbicaciones + after < stockReservado)
                return Conflict(new { mensaje = $"El nuevo stock dejaría existencias inferiores a las unidades reservadas ({stockReservado})." });
        }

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
