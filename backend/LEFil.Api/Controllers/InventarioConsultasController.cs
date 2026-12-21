using LEFil.Api.Data;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/inventarios")]
[Authorize]
public sealed class InventarioConsultasController : ControllerBase
{
    private readonly LeFilDbContext db;

    public InventarioConsultasController(LeFilDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    [RequierePermiso("inventario.ver")]
    public async Task<IActionResult> Consultar([FromQuery] long? idVariante, [FromQuery] long? idUbicacion, CancellationToken cancellationToken)
    {
        var query = from stock in db.Inventarios.AsNoTracking()
                    join variante in db.VariantesProducto.AsNoTracking() on stock.IdVariante equals variante.IdVariante
                    join producto in db.Productos.AsNoTracking() on variante.IdProducto equals producto.IdProducto
                    join talla in db.Tallas.AsNoTracking() on variante.IdTalla equals talla.IdTalla
                    join color in db.Colores.AsNoTracking() on variante.IdColor equals color.IdColor
                    join ubicacion in db.Ubicaciones.AsNoTracking() on stock.IdUbicacion equals ubicacion.IdUbicacion
                    select new
                    {
                        stock.IdInventario, stock.IdVariante, stock.IdUbicacion, variante.Sku,
                        producto = producto.Nombre, talla = talla.Codigo, color = color.Nombre,
                        ubicacion = ubicacion.Nombre, stock.Stock, stock.StockMinimo, stock.FechaActualizacion
                    };
        if (idVariante.HasValue) query = query.Where(x => x.IdVariante == idVariante.Value);
        if (idUbicacion.HasValue) query = query.Where(x => x.IdUbicacion == idUbicacion.Value);
        return Ok(await query.OrderBy(x => x.producto).ThenBy(x => x.talla).ThenBy(x => x.color).ThenBy(x => x.ubicacion).Take(500).ToListAsync(cancellationToken));
    }

    [HttpGet("movimientos")]
    [RequierePermiso("inventario.ver")]
    public async Task<IActionResult> Movimientos(
        [FromQuery] long? idVariante,
        [FromQuery] long? idUbicacion,
        [FromQuery] TipoMovimiento? tipo,
        [FromQuery] DateTimeOffset? desde,
        [FromQuery] DateTimeOffset? hasta,
        CancellationToken cancellationToken)
    {
        if (desde > hasta) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        var query = from movimiento in db.MovimientosInventario.AsNoTracking()
                    join kardexBase in db.KardexInventario.AsNoTracking() on movimiento.IdMovimiento equals kardexBase.IdMovimiento into kardexJoin
                    from kardex in kardexJoin.DefaultIfEmpty()
                    select new
                    {
                        movimiento.IdMovimiento, movimiento.IdVariante, movimiento.IdUbicacion, movimiento.IdUsuario,
                        movimiento.Tipo, movimiento.Cantidad, movimiento.Motivo, movimiento.FechaMovimiento,
                        stockAnterior = kardex == null ? (int?)null : kardex.StockAnterior,
                        stockPosterior = kardex == null ? (int?)null : kardex.StockPosterior,
                        kardexIdVenta = kardex == null ? (long?)null : kardex.IdVenta,
                        kardexIdCompra = kardex == null ? (long?)null : kardex.IdCompra
                    };
        if (idVariante.HasValue) query = query.Where(x => x.IdVariante == idVariante.Value);
        if (idUbicacion.HasValue) query = query.Where(x => x.IdUbicacion == idUbicacion.Value);
        if (tipo.HasValue) query = query.Where(x => x.Tipo == tipo.Value);
        if (desde.HasValue) query = query.Where(x => x.FechaMovimiento >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaMovimiento <= hasta.Value.UtcDateTime);
        return Ok(await query.OrderByDescending(x => x.FechaMovimiento).Take(500).ToListAsync(cancellationToken));
    }
}

[ApiController]
[Route("api/reportes")]
[Authorize]
public sealed class ReportesController : ControllerBase
{
    private readonly LeFilDbContext db;

    public ReportesController(LeFilDbContext db)
    {
        this.db = db;
    }

    [HttpGet("resumen")]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Resumen(CancellationToken cancellationToken)
    {
        var usuariosActivos = await db.Usuarios.CountAsync(x => x.Estado == EstadoRegistro.ACTIVO, cancellationToken);
        var clientes = await db.Clientes.CountAsync(cancellationToken);
        var productosActivos = await db.Productos.CountAsync(x => x.Estado == EstadoRegistro.ACTIVO, cancellationToken);
        var variantesActivas = await db.VariantesProducto.CountAsync(x => x.Estado == EstadoRegistro.ACTIVO, cancellationToken);
        var reservasActivas = await db.Reservas.CountAsync(x => ReservaVigencia.EstadosActivos.Contains(x.Estado) && x.FechaVencimiento > DateTime.UtcNow, cancellationToken);
        var ventas = await db.Ventas.CountAsync(cancellationToken);
        var pagosConfirmados = await db.Pagos.Where(x => x.Estado == EstadoPago.CONFIRMADO).SumAsync(x => (decimal?)x.Monto, cancellationToken) ?? 0m;
        var stockBajo = await db.Inventarios.CountAsync(x => x.Stock <= x.StockMinimo, cancellationToken);

        return Ok(new
        {
            usuariosActivos,
            clientes,
            productosActivos,
            variantesActivas,
            reservasActivas,
            ventas,
            pagosConfirmados,
            stockBajo
        });
    }

    [HttpGet("ventas")]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Ventas([FromQuery] DateTimeOffset? desde, [FromQuery] DateTimeOffset? hasta, [FromQuery] EstadoVenta? estado, CancellationToken cancellationToken)
    {
        if (!FechasValidas(desde, hasta)) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        var query = db.Ventas.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(x => x.FechaVenta >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaVenta <= hasta.Value.UtcDateTime);
        if (estado.HasValue) query = query.Where(x => x.Estado == estado.Value);
        var resultado = await query.OrderByDescending(x => x.FechaVenta).Take(500).Select(x => new
        {
            x.IdVenta, x.IdCliente, x.IdUsuario, x.FechaVenta, x.Estado,
            subtotalBruto = db.DetallesVenta.Where(d => d.IdVenta == x.IdVenta).Sum(d => (decimal?)(d.Cantidad * d.PrecioUnitario)) ?? 0,
            descuentoDetalle = db.DetallesVenta.Where(d => d.IdVenta == x.IdVenta).Sum(d => (decimal?)d.Descuento) ?? 0,
            descuentoCupones = db.VentasCupones.Where(c => c.IdVenta == x.IdVenta).Sum(c => (decimal?)c.DescuentoAplicado) ?? 0,
            pagos = db.Pagos.Where(p => p.IdVenta == x.IdVenta).Sum(p => (decimal?)p.Monto) ?? 0,
            totalNeto = Math.Max(
                (db.DetallesVenta.Where(d => d.IdVenta == x.IdVenta).Sum(d => (decimal?)(d.Cantidad * d.PrecioUnitario)) ?? 0)
                - (db.DetallesVenta.Where(d => d.IdVenta == x.IdVenta).Sum(d => (decimal?)d.Descuento) ?? 0)
                - (db.VentasCupones.Where(c => c.IdVenta == x.IdVenta).Sum(c => (decimal?)c.DescuentoAplicado) ?? 0), 0m)
        }).ToListAsync(cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("pagos")]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Pagos([FromQuery] DateTimeOffset? desde, [FromQuery] DateTimeOffset? hasta, [FromQuery] EstadoPago? estado, CancellationToken cancellationToken)
    {
        if (!FechasValidas(desde, hasta)) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        var query = db.Pagos.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(x => x.FechaPago >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaPago <= hasta.Value.UtcDateTime);
        if (estado.HasValue) query = query.Where(x => x.Estado == estado.Value);
        return Ok(await query.OrderByDescending(x => x.FechaPago).Take(500).ToListAsync(cancellationToken));
    }

    [HttpGet("reservas")]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Reservas([FromQuery] DateTimeOffset? desde, [FromQuery] DateTimeOffset? hasta, [FromQuery] EstadoReserva? estado, CancellationToken cancellationToken)
    {
        if (!FechasValidas(desde, hasta)) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        await ReservaVigencia.MarcarVencidasAsync(db, DateTime.UtcNow, cancellationToken);
        var query = db.Reservas.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(x => x.FechaReserva >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaReserva <= hasta.Value.UtcDateTime);
        if (estado.HasValue) query = query.Where(x => x.Estado == estado.Value);
        return Ok(await query.OrderByDescending(x => x.FechaReserva).Take(500).Select(x => new
        {
            x.IdReserva, x.IdCliente, x.FechaReserva, x.FechaVencimiento, x.Estado,
            cantidadLineas = db.DetallesReserva.Count(d => d.IdReserva == x.IdReserva),
            unidades = db.DetallesReserva.Where(d => d.IdReserva == x.IdReserva).Sum(d => (int?)d.Cantidad) ?? 0
        }).ToListAsync(cancellationToken));
    }

    [HttpGet("compras")]
    [RequierePermiso("compras.recibir")]
    public async Task<IActionResult> Compras([FromQuery] DateTimeOffset? desde, [FromQuery] DateTimeOffset? hasta, [FromQuery] EstadoCompra? estado, CancellationToken cancellationToken)
    {
        if (!FechasValidas(desde, hasta)) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        var query = db.Compras.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(x => x.FechaCompra >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaCompra <= hasta.Value.UtcDateTime);
        if (estado.HasValue) query = query.Where(x => x.Estado == estado.Value);
        return Ok(await query.OrderByDescending(x => x.FechaCompra).Take(500).Select(x => new
        {
            x.IdCompra, x.IdProveedor, x.IdUsuario, x.FechaCompra, x.NumeroComprobante, x.Estado,
            unidades = db.DetallesCompra.Where(d => d.IdCompra == x.IdCompra).Sum(d => (int?)d.Cantidad) ?? 0,
            totalCompra = db.DetallesCompra.Where(d => d.IdCompra == x.IdCompra).Sum(d => (decimal?)(d.Cantidad * d.CostoUnitario)) ?? 0
        }).ToListAsync(cancellationToken));
    }

    [HttpGet("inventario/movimientos")]
    [RequierePermiso("inventario.ver")]
    public Task<IActionResult> MovimientosInventario([FromQuery] DateTimeOffset? desde, [FromQuery] DateTimeOffset? hasta, [FromQuery] TipoMovimiento? tipo, CancellationToken cancellationToken) =>
        ReportarMovimientos(desde, hasta, tipo, cancellationToken);

    private async Task<IActionResult> ReportarMovimientos(DateTimeOffset? desde, DateTimeOffset? hasta, TipoMovimiento? tipo, CancellationToken cancellationToken)
    {
        if (!FechasValidas(desde, hasta)) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        var query = db.MovimientosInventario.AsNoTracking().AsQueryable();
        if (desde.HasValue) query = query.Where(x => x.FechaMovimiento >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaMovimiento <= hasta.Value.UtcDateTime);
        if (tipo.HasValue) query = query.Where(x => x.Tipo == tipo.Value);
        return Ok(await query.OrderByDescending(x => x.FechaMovimiento).Take(500).ToListAsync(cancellationToken));
    }

    private static bool FechasValidas(DateTimeOffset? desde, DateTimeOffset? hasta) => !desde.HasValue || !hasta.HasValue || desde.Value <= hasta.Value;
}
