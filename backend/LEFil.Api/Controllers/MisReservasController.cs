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
[Route("api/clientes/mis-reservas")]
[Authorize]
public sealed class MisReservasController : ControllerBase
{
    private static readonly EstadoReserva[] EstadosQueReservanStock = [EstadoReserva.PENDIENTE, EstadoReserva.CONFIRMADA];
    private const int DiasVencimientoPorDefecto = 3;
    private const int DiasVencimientoMaximos = 30;
    private readonly LeFilDbContext _db;

    public MisReservasController(LeFilDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente is null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente para esta cuenta." });
        }

        await ReservaVigencia.MarcarVencidasAsync(_db, DateTime.UtcNow, cancellationToken);
        var reservas = await _db.Reservas.AsNoTracking()
            .Where(r => r.IdCliente == cliente.IdCliente)
            .OrderByDescending(r => r.FechaReserva)
            .Take(100)
            .ToListAsync(cancellationToken);

        var ids = reservas.Select(r => r.IdReserva).ToArray();
        var detallesPorReserva = await ConsultarDetallesPorReservaAsync(ids, cancellationToken);

        var resultado = reservas.Select(r => MapearResumen(r, detallesPorReserva.GetValueOrDefault(r.IdReserva) ?? [])).ToList();
        return Ok(resultado);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente is null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente para esta cuenta." });
        }

        await ReservaVigencia.MarcarVencidasAsync(_db, DateTime.UtcNow, cancellationToken);
        var reserva = await _db.Reservas.AsNoTracking()
            .SingleOrDefaultAsync(r => r.IdReserva == id && r.IdCliente == cliente.IdCliente, cancellationToken);
        if (reserva is null)
        {
            return NotFound(new { mensaje = "No se encontró la reserva solicitada." });
        }

        var detallesPorReserva = await ConsultarDetallesPorReservaAsync([reserva.IdReserva], cancellationToken);
        return Ok(MapearResumen(reserva, detallesPorReserva.GetValueOrDefault(reserva.IdReserva) ?? []));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CrearMiReservaRequest request, CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente is null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente para esta cuenta." });
        }

        if (request.Detalles is null || request.Detalles.Count == 0 || request.Detalles.Any(x => x.Cantidad < 1))
        {
            return BadRequest(new { mensaje = "La reserva debe incluir al menos una prenda con cantidad mayor que cero." });
        }

        if (request.Detalles.Select(x => x.IdVariante).Distinct().Count() != request.Detalles.Count)
        {
            return BadRequest(new { mensaje = "Cada variante debe aparecer una sola vez en la reserva." });
        }

        if (request.Observaciones?.Length > 500)
        {
            return BadRequest(new { mensaje = "Las observaciones no pueden superar 500 caracteres." });
        }

        var ahora = DateTimeOffset.UtcNow;
        var fechaVencimiento = request.FechaVencimiento ?? ahora.AddDays(DiasVencimientoPorDefecto);
        if (fechaVencimiento <= ahora)
        {
            return BadRequest(new { mensaje = "La fecha de vencimiento debe ser posterior a la fecha actual." });
        }
        if (fechaVencimiento > ahora.AddDays(DiasVencimientoMaximos))
        {
            return BadRequest(new { mensaje = $"La reserva no puede superar los {DiasVencimientoMaximos} días de vigencia." });
        }

        var idsVariantes = request.Detalles.Select(x => x.IdVariante).ToArray();
        var variantesActivas = await (from v in _db.VariantesProducto
                                      join p in _db.Productos on v.IdProducto equals p.IdProducto
                                      where idsVariantes.Contains(v.IdVariante)
                                            && v.Estado == EstadoRegistro.ACTIVO
                                            && p.Estado == EstadoRegistro.ACTIVO
                                      select v).ToDictionaryAsync(v => v.IdVariante, cancellationToken);

        if (variantesActivas.Count != idsVariantes.Length)
        {
            return BadRequest(new { mensaje = "Una o más variantes no existen o no están disponibles." });
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await ReservaVigencia.MarcarVencidasAsync(_db, DateTime.UtcNow, cancellationToken);

        foreach (var linea in request.Detalles)
        {
            var stockTotal = await _db.Inventarios
                .Where(x => x.IdVariante == linea.IdVariante)
                .SumAsync(x => (int?)x.Stock, cancellationToken) ?? 0;

            var stockReservado = await ReservaVigencia.DetallesComprometidos(_db, DateTime.UtcNow)
                .Where(d => d.IdVariante == linea.IdVariante)
                .SumAsync(d => (int?)d.Cantidad, cancellationToken) ?? 0;

            var disponible = stockTotal - stockReservado;
            if (linea.Cantidad > disponible)
            {
                var sku = variantesActivas[linea.IdVariante].Sku;
                return Conflict(new { mensaje = $"No hay existencias disponibles suficientes para la variante {sku} (disponible: {Math.Max(0, disponible)})." });
            }
        }

        var reserva = new Reserva
        {
            IdCliente = cliente.IdCliente,
            FechaReserva = ahora.UtcDateTime,
            FechaVencimiento = fechaVencimiento.UtcDateTime,
            Estado = EstadoReserva.PENDIENTE,
            Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim()
        };

        _db.Reservas.Add(reserva);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var linea in request.Detalles)
        {
            _db.DetallesReserva.Add(new DetalleReserva
            {
                IdReserva = reserva.IdReserva,
                IdVariante = linea.IdVariante,
                Cantidad = linea.Cantidad,
                PrecioUnitario = variantesActivas[linea.IdVariante].Precio
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var detallesPorReserva = await ConsultarDetallesPorReservaAsync([reserva.IdReserva], cancellationToken);
        var resumen = MapearResumen(reserva, detallesPorReserva.GetValueOrDefault(reserva.IdReserva) ?? []);
        return CreatedAtAction(nameof(GetById), new { id = reserva.IdReserva }, resumen);
    }

    [HttpPut("{id:long}/cancelar")]
    public async Task<IActionResult> Cancel(long id, CancellationToken cancellationToken)
    {
        var cliente = await ObtenerClienteActualAsync(cancellationToken);
        if (cliente is null)
        {
            return NotFound(new { mensaje = "No se encontró el perfil de cliente para esta cuenta." });
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await ReservaVigencia.MarcarVencidasAsync(_db, DateTime.UtcNow, cancellationToken);

        var reserva = await _db.Reservas
            .SingleOrDefaultAsync(r => r.IdReserva == id && r.IdCliente == cliente.IdCliente, cancellationToken);
        if (reserva is null)
        {
            return NotFound(new { mensaje = "No se encontró la reserva solicitada." });
        }

        if (!EstadosQueReservanStock.Contains(reserva.Estado))
        {
            return Conflict(new { mensaje = $"No se puede cancelar una reserva en estado {reserva.Estado}." });
        }

        reserva.Estado = EstadoReserva.CANCELADA;
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new { idReserva = reserva.IdReserva, estado = reserva.Estado, mensaje = "Reserva cancelada correctamente." });
    }

    private async Task<Cliente?> ObtenerClienteActualAsync(CancellationToken cancellationToken)
    {
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        if (idUsuario is null)
        {
            return null;
        }

        return await _db.Clientes.SingleOrDefaultAsync(x => x.IdUsuario == idUsuario.Value, cancellationToken);
    }

    private async Task<Dictionary<long, List<MisReservasDetalleDto>>> ConsultarDetallesPorReservaAsync(long[] idsReserva, CancellationToken cancellationToken)
    {
        if (idsReserva.Length == 0)
        {
            return [];
        }

        var lineas = await (from d in _db.DetallesReserva.AsNoTracking()
                            join v in _db.VariantesProducto.AsNoTracking() on d.IdVariante equals v.IdVariante
                            join p in _db.Productos.AsNoTracking() on v.IdProducto equals p.IdProducto
                            join t in _db.Tallas.AsNoTracking() on v.IdTalla equals t.IdTalla
                            join c in _db.Colores.AsNoTracking() on v.IdColor equals c.IdColor
                            where idsReserva.Contains(d.IdReserva)
                            select new
                            {
                                d.IdReserva,
                                Detalle = new MisReservasDetalleDto
                                {
                                    IdDetalleReserva = d.IdDetalleReserva,
                                    IdVariante = d.IdVariante,
                                    IdProducto = p.IdProducto,
                                    Producto = p.Nombre,
                                    Sku = v.Sku,
                                    Talla = t.Codigo,
                                    Color = c.Nombre,
                                    Cantidad = d.Cantidad,
                                    PrecioUnitario = d.PrecioUnitario,
                                    Subtotal = d.Cantidad * d.PrecioUnitario
                                }
                            }).ToListAsync(cancellationToken);

        return lineas.GroupBy(x => x.IdReserva)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Detalle).ToList());
    }

    private static MisReservasResumenDto MapearResumen(Reserva reserva, List<MisReservasDetalleDto> detalles)
    {
        return new MisReservasResumenDto
        {
            IdReserva = reserva.IdReserva,
            FechaReserva = reserva.FechaReserva,
            FechaVencimiento = reserva.FechaVencimiento,
            Estado = reserva.Estado,
            Observaciones = reserva.Observaciones,
            Total = detalles.Sum(d => d.Subtotal),
            TotalUnidades = detalles.Sum(d => d.Cantidad),
            Detalles = detalles
        };
    }
}
