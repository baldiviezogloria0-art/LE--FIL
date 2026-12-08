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
[Route("api/ventas")]
[Authorize(Roles = "ADMINISTRADOR,VENDEDOR,CLIENTE")]
public sealed class VentasController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public VentasController(LeFilDbContext db)
    {
        _db = db;
    }


    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = _db.Ventas.AsNoTracking().AsQueryable();
        if (User.IsInRole("CLIENTE"))
        {
            var customerId = await CurrentCustomerId(cancellationToken);
            if (customerId is null) return Forbid();
            query = query.Where(x => x.IdCliente == customerId.Value);
        }
        return Ok(await query.OrderByDescending(x => x.FechaVenta).Take(200).ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var sale = await _db.Ventas.AsNoTracking().SingleOrDefaultAsync(x => x.IdVenta == id, cancellationToken);
        if (sale is null) return NotFound();
        if (User.IsInRole("CLIENTE") && sale.IdCliente != await CurrentCustomerId(cancellationToken)) return Forbid();
        var lines = await _db.DetalleVentas.AsNoTracking().Where(x => x.IdVenta == id).ToListAsync(cancellationToken);
        var payments = await _db.Pagos.AsNoTracking().Where(x => x.IdVenta == id).ToListAsync(cancellationToken);
        return Ok(new { venta = sale, lineas = lines, pagos = payments });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CrearVentaRequest request, CancellationToken cancellationToken)
    {
        if (!new[] { "EFECTIVO", "QR", "TRANSFERENCIA", "TARJETA", "OTRO" }.Contains(request.MetodoPago))
            return BadRequest(new { mensaje = "Método de pago no válido." });
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        var customerId = User.IsInRole("CLIENTE") ? await CurrentCustomerId(cancellationToken) : request.IdCliente;
        if (customerId is null || !await _db.Clientes.AnyAsync(x => x.IdCliente == customerId.Value, cancellationToken))
            return BadRequest(new { mensaje = "El cliente indicado no existe." });
        if (!await _db.Ubicacions.AnyAsync(x => x.IdUbicacion == request.IdUbicacion, cancellationToken))
            return BadRequest(new { mensaje = "La ubicación indicada no existe." });

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var grouped = request.Lineas.GroupBy(x => x.IdVariante)
            .Select(x => new { IdVariante = x.Key, Cantidad = x.Sum(y => y.Cantidad) }).ToList();
        var saleLines = new List<(VarianteProducto Variant, Inventario Stock, int Quantity)>();
        decimal total = 0;
        foreach (var line in grouped)
        {
            var variant = await _db.VarianteProductos.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.Estado == "ACTIVA", cancellationToken);
            if (variant is null) return BadRequest(new { mensaje = $"La variante {line.IdVariante} no existe o está inactiva." });
            var stock = await _db.Inventarios.SingleOrDefaultAsync(x => x.IdVariante == line.IdVariante && x.IdUbicacion == request.IdUbicacion, cancellationToken);
            if (stock is null || stock.Stock < line.Cantidad)
                return Conflict(new { mensaje = $"No hay existencias suficientes para la variante {line.IdVariante}." });
            saleLines.Add((variant, stock, line.Cantidad));
            total += variant.Precio * line.Cantidad;
        }

        Cupon? coupon = null;
        decimal discount = 0;
        if (!string.IsNullOrWhiteSpace(request.CodigoCupon))
        {
            var code = request.CodigoCupon.Trim().ToUpperInvariant();
            coupon = await _db.Cupons.SingleOrDefaultAsync(x => x.Codigo == code && x.Estado == "ACTIVO", cancellationToken);
            if (coupon is null || coupon.FechaInicio > DateTime.UtcNow || coupon.FechaFin < DateTime.UtcNow)
                return BadRequest(new { mensaje = "El cupón no existe, está inactivo o está fuera de vigencia." });
            var uses = await _db.VentaCupons.CountAsync(x => x.IdCupon == coupon.IdCupon, cancellationToken);
            if (uses >= coupon.UsosMaximos)
                return Conflict(new { mensaje = "El cupón alcanzó su máximo de usos." });
            discount = coupon.TipoDescuento == "PORCENTAJE"
                ? Math.Round(total * coupon.Valor / 100m, 2)
                : coupon.Valor;
            discount = Math.Min(discount, total);
        }
        var finalTotal = total - discount;

        var sale = new Venta
        {
            IdCliente = customerId.Value,
            IdUsuario = userId,
            FechaVenta = DateTime.UtcNow,
            Subtotal = total,
            Descuento = discount,
            Total = finalTotal,
            Estado = finalTotal == 0 ? "PENDIENTE" : "PAGADA"
        };
        _db.Ventas.Add(sale);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var (variant, stock, quantity) in saleLines)
        {
            _db.DetalleVentas.Add(new DetalleVenta
            {
                IdVenta = sale.IdVenta,
                IdVariante = variant.IdVariante,
                Cantidad = quantity,
                PrecioUnitario = variant.Precio,
                Descuento = 0
            });
            var before = stock.Stock;
            stock.Stock -= quantity;
            stock.FechaActualizacion = DateTime.UtcNow;
            var movement = new MovimientoInventario
            {
                IdVariante = variant.IdVariante,
                IdUbicacion = request.IdUbicacion,
                IdUsuario = userId,
                Tipo = "SALIDA",
                Cantidad = quantity,
                Motivo = $"Venta #{sale.IdVenta}",
                FechaMovimiento = DateTime.UtcNow
            };
            _db.MovimientoInventarios.Add(movement);
            await _db.SaveChangesAsync(cancellationToken);
            _db.KardexInventarios.Add(new KardexInventario
            {
                IdMovimiento = movement.IdMovimiento,
                StockAnterior = before,
                StockPosterior = stock.Stock,
                ReferenciaTipo = "VENTA",
                ReferenciaId = sale.IdVenta,
                FechaRegistro = DateTime.UtcNow
            });
        }
        _db.Pagos.Add(new Pago
        {
            IdVenta = sale.IdVenta,
            FechaPago = DateTime.UtcNow,
            Monto = finalTotal,
            Metodo = request.MetodoPago,
            Referencia = request.ReferenciaPago,
            Estado = "CONFIRMADO"
        });
        _db.ControlOperacionInventarios.Add(new ControlOperacionInventario
        {
            TipoOperacion = "VENTA",
            IdReferencia = sale.IdVenta,
            IdUbicacion = request.IdUbicacion,
            IdUsuario = userId,
            FechaProcesamiento = DateTime.UtcNow
        });
        if (coupon is not null)
            _db.VentaCupons.Add(new VentaCupon
            {
                IdVenta = sale.IdVenta,
                IdCupon = coupon.IdCupon,
                DescuentoAplicado = discount
            });
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = sale.IdVenta }, new { venta = sale, lineas = request.Lineas, descuento = discount });
    }

    private async Task<int?> CurrentCustomerId(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return null;
        return await _db.Clientes.Where(x => x.IdUsuario == userId)
            .Select(x => (int?)x.IdCliente).SingleOrDefaultAsync(cancellationToken);
    }
}
