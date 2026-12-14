using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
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
        if (!Enum.IsDefined(request.MetodoPago))
            return BadRequest(new { mensaje = "El método de pago no es válido." });
        if (!await _db.Clientes.AnyAsync(x => x.IdCliente == request.IdCliente, cancellationToken))
            return BadRequest(new { mensaje = "No se encontró el cliente." });

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        Reserva? reservaConvertida = null;
        if (request.IdReserva.HasValue)
        {
            reservaConvertida = await _db.Reservas.SingleOrDefaultAsync(x => x.IdReserva == request.IdReserva.Value, cancellationToken);
            if (reservaConvertida is null || reservaConvertida.IdCliente != request.IdCliente
                || reservaConvertida.Estado is not (EstadoReserva.PENDIENTE or EstadoReserva.CONFIRMADA))
                return Conflict(new { mensaje = "La reserva no existe, no pertenece al cliente o ya no está activa." });

            var reservados = await _db.DetallesReserva.Where(x => x.IdReserva == reservaConvertida.IdReserva)
                .GroupBy(x => x.IdVariante).Select(g => new { IdVariante = g.Key, Cantidad = g.Sum(x => x.Cantidad) }).ToListAsync(cancellationToken);
            var vendidos = request.Detalles.GroupBy(x => x.IdVariante)
                .Select(g => new { IdVariante = g.Key, Cantidad = g.Sum(x => x.Cantidad) }).OrderBy(x => x.IdVariante).ToArray();
            if (!reservados.OrderBy(x => x.IdVariante).Select(x => (x.IdVariante, x.Cantidad))
                .SequenceEqual(vendidos.Select(x => (x.IdVariante, x.Cantidad))))
                return Conflict(new { mensaje = "Para convertir la reserva, la venta debe incluir exactamente todas sus variantes y cantidades." });
        }
        decimal subtotal = 0;
        var lineas = new List<(VarianteProducto Variante, Inventario Inventario, int Cantidad)>();
        foreach (var line in request.Detalles.GroupBy(x => x.IdVariante).Select(g => new { IdVariante = g.Key, Cantidad = g.Sum(x => x.Cantidad) }))
        {
            var variant = await _db.VariantesProducto.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.Estado == EstadoRegistro.ACTIVO, cancellationToken);
            var stock = await _db.Inventarios.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.IdUbicacion == request.IdUbicacion, cancellationToken);
            var reservasQuery = from detalle in _db.DetallesReserva
                                join reserva in _db.Reservas on detalle.IdReserva equals reserva.IdReserva
                                where detalle.IdVariante == line.IdVariante
                                    && (reserva.Estado == EstadoReserva.PENDIENTE || reserva.Estado == EstadoReserva.CONFIRMADA)
                                select new { reserva.IdReserva, detalle.Cantidad };
            if (reservaConvertida is not null)
                reservasQuery = reservasQuery.Where(x => x.IdReserva != reservaConvertida.IdReserva);
            var stockReservado = await reservasQuery.SumAsync(x => (int?)x.Cantidad, cancellationToken) ?? 0;
            var stockTotal = await _db.Inventarios.Where(x => x.IdVariante == line.IdVariante).SumAsync(x => (int?)x.Stock, cancellationToken) ?? 0;
            if (variant is null || stock is null || stock.Stock < line.Cantidad || stockTotal - stockReservado < line.Cantidad)
                return Conflict(new { mensaje = "No hay suficiente stock para uno de los productos." });

            subtotal += variant.Precio * line.Cantidad;
            lineas.Add((variant, stock, line.Cantidad));
        }

        decimal discount = 0;
        Cupon? couponToApply = null;
        if (!string.IsNullOrWhiteSpace(request.CodigoCupon))
        {
            couponToApply = await _db.Cupones.SingleOrDefaultAsync(x => x.Codigo == request.CodigoCupon.Trim().ToUpperInvariant()
                && x.Estado == EstadoRegistro.ACTIVO && x.FechaInicio <= DateTime.UtcNow && x.FechaFin >= DateTime.UtcNow, cancellationToken);
            if (couponToApply is null) return BadRequest(new { mensaje = "El cupón no existe, está inactivo o ya venció." });
            var uses = await _db.VentasCupones.CountAsync(x => x.IdCupon == couponToApply.IdCupon, cancellationToken);
            if (uses >= couponToApply.UsosMaximos) return BadRequest(new { mensaje = "El cupón ya llegó a su límite de usos." });
            discount = couponToApply.TipoDescuento == TipoDescuento.PORCENTAJE
                ? subtotal * couponToApply.Valor / 100m
                : couponToApply.Valor;
            discount = Math.Min(discount, subtotal);
            if (subtotal - discount <= 0) return BadRequest(new { mensaje = "El cupón debe dejar un total mayor que cero." });
        }
        var total = subtotal - discount;
        if (total <= 0) return BadRequest(new { mensaje = "El total de la venta debe ser mayor que cero." });

        if (request.IdDireccion is long addressId)
        {
            if (!await _db.DireccionesCliente.AnyAsync(x => x.IdDireccion == addressId && x.IdCliente == request.IdCliente, cancellationToken))
                return BadRequest(new { mensaje = "La dirección no pertenece al cliente de la venta." });
        }

        var sale = new Venta { IdCliente = request.IdCliente, IdUsuario = userId, FechaVenta = DateTime.UtcNow, Estado = EstadoVenta.PAGADA };
        _db.Ventas.Add(sale);
        await _db.SaveChangesAsync(cancellationToken);

        var audit = new List<(MovimientoInventario Movimiento, int Antes, int Despues)>();
        foreach (var item in lineas)
        {
            var before = item.Inventario.Stock;
            item.Inventario.Stock -= item.Cantidad;
            item.Inventario.FechaActualizacion = DateTime.UtcNow;
            _db.DetallesVenta.Add(new DetalleVenta
            {
                IdVenta = sale.IdVenta, IdVariante = item.Variante.IdVariante,
                Cantidad = item.Cantidad, PrecioUnitario = item.Variante.Precio
            });
            var movement = new MovimientoInventario
            {
                IdVariante = item.Variante.IdVariante, IdUbicacion = request.IdUbicacion,
                IdUsuario = userId, Tipo = TipoMovimiento.SALIDA, Cantidad = item.Cantidad,
                Motivo = "Venta", FechaMovimiento = DateTime.UtcNow
            };
            _db.MovimientosInventario.Add(movement);
            audit.Add((movement, before, item.Inventario.Stock));
        }
        await _db.SaveChangesAsync(cancellationToken);
        foreach (var item in audit)
            _db.KardexInventario.Add(new KardexInventario { IdMovimiento = item.Movimiento.IdMovimiento, IdVenta = sale.IdVenta, StockAnterior = item.Antes, StockPosterior = item.Despues, FechaRegistro = DateTime.UtcNow });

        if (couponToApply is not null)
            _db.VentasCupones.Add(new VentaCupon { IdVenta = sale.IdVenta, IdCupon = couponToApply.IdCupon, DescuentoAplicado = discount });
        _db.Pagos.Add(new Pago { IdVenta = sale.IdVenta, FechaPago = DateTime.UtcNow, Monto = total, Metodo = request.MetodoPago, Estado = EstadoPago.CONFIRMADO });
        _db.ControlesInventario.Add(new ControlOperacionInventario { IdVenta = sale.IdVenta, IdUbicacion = request.IdUbicacion, IdUsuario = userId, FechaProcesamiento = DateTime.UtcNow });
        if (request.IdDireccion is long shippingAddressId)
            _db.Envios.Add(new Envio { IdVenta = sale.IdVenta, IdDireccion = shippingAddressId, CostoEnvio = 0, Estado = EstadoEnvio.PENDIENTE });
        if (reservaConvertida is not null) reservaConvertida.Estado = EstadoReserva.CONVERTIDA_VENTA;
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
