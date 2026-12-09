using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/ventas")]
[Authorize]
public class VentasController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public VentasController(LeFilDbContext db) => _db = db;

    [HttpPost]
    [RequierePermiso("ventas.crear")]
    public async Task<IActionResult> Create(CrearVentaRequest request, CancellationToken cancellationToken)
    {
        if (!long.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId)) return Unauthorized();
        if (request.Detalles.Count == 0 || request.Detalles.Any(x => x.Cantidad < 1))
            return BadRequest(new { mensaje = "Agrega productos con una cantidad mayor a cero." });
        if (!await _db.Clientes.AnyAsync(x => x.IdCliente == request.IdCliente, cancellationToken))
            return BadRequest(new { mensaje = "No se encontró el cliente." });

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var sale = new Venta { IdCliente = request.IdCliente, IdUsuario = userId, FechaVenta = DateTime.UtcNow, Estado = EstadoVenta.PAGADA };
        _db.Ventas.Add(sale);
        await _db.SaveChangesAsync(cancellationToken);

        decimal subtotal = 0;
        var audit = new List<(MovimientoInventario Movimiento, int Antes, int Despues)>();
        foreach (var line in request.Detalles.GroupBy(x => x.IdVariante).Select(g => new { IdVariante = g.Key, Cantidad = g.Sum(x => x.Cantidad) }))
        {
            var variant = await _db.VariantesProducto.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.Estado == EstadoRegistro.ACTIVO, cancellationToken);
            var stock = await _db.Inventarios.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.IdUbicacion == request.IdUbicacion, cancellationToken);
            if (variant is null || stock is null || stock.Stock < line.Cantidad)
                return Conflict(new { mensaje = "No hay suficiente stock para uno de los productos." });

            var before = stock.Stock;
            stock.Stock -= line.Cantidad;
            stock.FechaActualizacion = DateTime.UtcNow;
            subtotal += variant.Precio * line.Cantidad;
            _db.DetallesVenta.Add(new DetalleVenta { IdVenta = sale.IdVenta, IdVariante = variant.IdVariante, Cantidad = line.Cantidad, PrecioUnitario = variant.Precio });
            var movement = new MovimientoInventario { IdVariante = variant.IdVariante, IdUbicacion = request.IdUbicacion, IdUsuario = userId, Tipo = TipoMovimiento.SALIDA, Cantidad = line.Cantidad, Motivo = "Venta", FechaMovimiento = DateTime.UtcNow };
            _db.MovimientosInventario.Add(movement);
            audit.Add((movement, before, stock.Stock));
        }

        await _db.SaveChangesAsync(cancellationToken);
        foreach (var item in audit)
            _db.KardexInventario.Add(new KardexInventario { IdMovimiento = item.Movimiento.IdMovimiento, IdVenta = sale.IdVenta, StockAnterior = item.Antes, StockPosterior = item.Despues, FechaRegistro = DateTime.UtcNow });
        decimal discount = 0;
        if (!string.IsNullOrWhiteSpace(request.CodigoCupon))
        {
            var coupon = await _db.Cupones.SingleOrDefaultAsync(x => x.Codigo == request.CodigoCupon.Trim().ToUpperInvariant()
                && x.Estado == EstadoRegistro.ACTIVO && x.FechaInicio <= DateTime.UtcNow && x.FechaFin >= DateTime.UtcNow, cancellationToken);
            if (coupon is null) return BadRequest(new { mensaje = "El cupón no existe, está inactivo o ya venció." });
            var uses = await _db.VentasCupones.CountAsync(x => x.IdCupon == coupon.IdCupon, cancellationToken);
            if (uses >= coupon.UsosMaximos) return BadRequest(new { mensaje = "El cupón ya llegó a su límite de usos." });
            discount = coupon.TipoDescuento == TipoDescuento.PORCENTAJE
                ? subtotal * coupon.Valor / 100m
                : coupon.Valor;
            discount = Math.Min(discount, subtotal);
            if (subtotal - discount <= 0) return BadRequest(new { mensaje = "El cupón debe dejar un total mayor que cero." });
            _db.VentasCupones.Add(new VentaCupon { IdVenta = sale.IdVenta, IdCupon = coupon.IdCupon, DescuentoAplicado = discount });
        }
        var total = subtotal - discount;
        if (total <= 0) return BadRequest(new { mensaje = "El total de la venta debe ser mayor que cero." });
        _db.Pagos.Add(new Pago { IdVenta = sale.IdVenta, FechaPago = DateTime.UtcNow, Monto = total, Metodo = request.MetodoPago, Estado = EstadoPago.CONFIRMADO });
        _db.ControlesInventario.Add(new ControlOperacionInventario { IdVenta = sale.IdVenta, IdUbicacion = request.IdUbicacion, IdUsuario = userId, FechaProcesamiento = DateTime.UtcNow });

        if (request.IdDireccion is long addressId)
        {
            var customerUserId = await _db.Clientes.Where(x => x.IdCliente == request.IdCliente).Select(x => x.IdUsuario).SingleAsync(cancellationToken);
            if (!await _db.DireccionesCliente.AnyAsync(x => x.IdDireccion == addressId && x.IdCliente == request.IdCliente, cancellationToken))
                return BadRequest(new { mensaje = "La dirección no pertenece al cliente de la venta." });
            _db.Envios.Add(new Envio { IdVenta = sale.IdVenta, IdDireccion = addressId, CostoEnvio = 0, Estado = EstadoEnvio.PENDIENTE });
        }

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { venta = sale.IdVenta, subtotal, descuento = discount, total, mensaje = "Venta guardada y stock actualizado." });
    }

    [HttpGet]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await _db.Ventas.AsNoTracking().OrderByDescending(x => x.FechaVenta).Take(200).ToListAsync(cancellationToken));
}

[ApiController]
[Route("api/compras")]
[Authorize]
public class ComprasController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public ComprasController(LeFilDbContext db) => _db = db;

    [HttpPost]
    [RequierePermiso("compras.crear")]
    public async Task<IActionResult> Create(CrearCompraRequest request, CancellationToken cancellationToken)
    {
        if (!long.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId)) return Unauthorized();
        if (request.Detalles.Count == 0 || request.Detalles.Any(x => x.Cantidad < 1 || x.CostoUnitario < 0))
            return BadRequest(new { mensaje = "Agrega productos con cantidad válida y costo igual o mayor que cero." });
        if (!await _db.Proveedores.AnyAsync(x => x.IdProveedor == request.IdProveedor, cancellationToken))
            return BadRequest(new { mensaje = "No se encontró el proveedor." });

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var purchase = new Compra { IdProveedor = request.IdProveedor, IdUsuario = userId, FechaCompra = DateTime.UtcNow, NumeroComprobante = request.NumeroComprobante, Estado = EstadoCompra.RECIBIDA };
        _db.Compras.Add(purchase);
        await _db.SaveChangesAsync(cancellationToken);
        var audit = new List<(MovimientoInventario Movimiento, int Antes, int Despues)>();

        foreach (var line in request.Detalles.GroupBy(x => new { x.IdVariante, x.CostoUnitario }).Select(g => new { g.Key.IdVariante, g.Key.CostoUnitario, Cantidad = g.Sum(x => x.Cantidad) }))
        {
            if (!await _db.VariantesProducto.AnyAsync(x => x.IdVariante == line.IdVariante, cancellationToken))
                return BadRequest(new { mensaje = "No se encontró una de las variantes del producto." });
            var stock = await _db.Inventarios.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.IdUbicacion == request.IdUbicacion, cancellationToken);
            var before = stock?.Stock ?? 0;
            if (stock is null)
            {
                stock = new Inventario { IdVariante = line.IdVariante, IdUbicacion = request.IdUbicacion, Stock = line.Cantidad, FechaActualizacion = DateTime.UtcNow };
                _db.Inventarios.Add(stock);
            }
            else
            {
                stock.Stock += line.Cantidad;
                stock.FechaActualizacion = DateTime.UtcNow;
            }
            _db.DetallesCompra.Add(new DetalleCompra { IdCompra = purchase.IdCompra, IdVariante = line.IdVariante, Cantidad = line.Cantidad, CostoUnitario = line.CostoUnitario });
            var movement = new MovimientoInventario { IdVariante = line.IdVariante, IdUbicacion = request.IdUbicacion, IdUsuario = userId, Tipo = TipoMovimiento.ENTRADA, Cantidad = line.Cantidad, Motivo = "Compra recibida", FechaMovimiento = DateTime.UtcNow };
            _db.MovimientosInventario.Add(movement);
            audit.Add((movement, before, before + line.Cantidad));
        }

        await _db.SaveChangesAsync(cancellationToken);
        foreach (var item in audit)
            _db.KardexInventario.Add(new KardexInventario { IdMovimiento = item.Movimiento.IdMovimiento, IdCompra = purchase.IdCompra, StockAnterior = item.Antes, StockPosterior = item.Despues, FechaRegistro = DateTime.UtcNow });
        _db.ControlesInventario.Add(new ControlOperacionInventario { IdCompra = purchase.IdCompra, IdUbicacion = request.IdUbicacion, IdUsuario = userId, FechaProcesamiento = DateTime.UtcNow });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { compra = purchase.IdCompra, mensaje = "Compra guardada y stock actualizado." });
    }

    [HttpGet]
    [RequierePermiso("compras.recibir")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await _db.Compras.AsNoTracking().OrderByDescending(x => x.FechaCompra).Take(200).ToListAsync(cancellationToken));
}
