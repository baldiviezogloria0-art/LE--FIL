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
[Route("api/reservas")]
[Authorize]
public sealed class ReservasOperacionesController : ControllerBase
{
    private readonly LeFilDbContext db;

    public ReservasOperacionesController(LeFilDbContext db)
    {
        this.db = db;
    }

    private static readonly EstadoReserva[] EstadosQueReservanStock = [EstadoReserva.PENDIENTE, EstadoReserva.CONFIRMADA];

    [HttpGet]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Listar([FromQuery] EstadoReserva? estado, [FromQuery] DateTimeOffset? desde, [FromQuery] DateTimeOffset? hasta, CancellationToken cancellationToken)
    {
        if (desde > hasta) return BadRequest(new { mensaje = "La fecha desde no puede ser posterior a la fecha hasta." });
        await ReservaVigencia.MarcarVencidasAsync(db, DateTime.UtcNow, cancellationToken);
        var query = db.Reservas.AsNoTracking().AsQueryable();
        if (estado.HasValue) query = query.Where(x => x.Estado == estado.Value);
        if (desde.HasValue) query = query.Where(x => x.FechaReserva >= desde.Value.UtcDateTime);
        if (hasta.HasValue) query = query.Where(x => x.FechaReserva <= hasta.Value.UtcDateTime);

        var reservas = await query.OrderByDescending(x => x.FechaReserva).Take(200)
            .Select(x => new
            {
                x.IdReserva, x.IdCliente, x.FechaReserva, x.FechaVencimiento, x.Estado, x.Observaciones,
                detalles = db.DetallesReserva.Where(d => d.IdReserva == x.IdReserva)
                    .Select(d => new { d.IdDetalleReserva, d.IdVariante, d.Cantidad, d.PrecioUnitario }).ToList()
            }).ToListAsync(cancellationToken);
        return Ok(reservas);
    }

    [HttpGet("{id:long}")]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Obtener(long id, CancellationToken cancellationToken)
    {
        var reserva = await db.Reservas.AsNoTracking().Where(x => x.IdReserva == id)
            .Select(x => new
            {
                x.IdReserva, x.IdCliente, x.FechaReserva, x.FechaVencimiento, x.Estado, x.Observaciones,
                detalles = db.DetallesReserva.Where(d => d.IdReserva == x.IdReserva)
                    .Select(d => new { d.IdDetalleReserva, d.IdVariante, d.Cantidad, d.PrecioUnitario }).ToList()
            }).SingleOrDefaultAsync(cancellationToken);
        return reserva is null ? NotFound() : Ok(reserva);
    }

    [HttpPost("vencer")]
    [RequierePermiso("ventas.crear")]
    public async Task<IActionResult> MarcarVencidas(CancellationToken cancellationToken)
    {
        var total = await ReservaVigencia.MarcarVencidasAsync(db, DateTime.UtcNow, cancellationToken);
        return Ok(new { reservasVencidas = total, mensaje = $"Se marcaron {total} reserva(s) como vencidas y se liberó su stock." });
    }

    [HttpPost]
    [RequierePermiso("ventas.crear")]
    public async Task<IActionResult> Crear(ReservaRequest request, CancellationToken cancellationToken)
    {
        var validacion = await ValidarRequest(request, null, cancellationToken);
        if (validacion is not null) return validacion;

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await ReservaVigencia.MarcarVencidasAsync(db, DateTime.UtcNow, cancellationToken);
        if (EstadosQueReservanStock.Contains(request.Estado))
        {
            var disponibilidad = await ValidarDisponibilidad(request.Detalles, null, cancellationToken);
            if (disponibilidad is not null) return Conflict(new { mensaje = disponibilidad });
        }

        var reserva = new Reserva
        {
            IdCliente = request.IdCliente,
            FechaReserva = request.FechaReserva.UtcDateTime,
            FechaVencimiento = request.FechaVencimiento.UtcDateTime,
            Estado = request.Estado,
            Observaciones = request.Observaciones?.Trim()
        };
        db.Reservas.Add(reserva);
        await db.SaveChangesAsync(cancellationToken);
        await GuardarDetalles(reserva.IdReserva, request.Detalles, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { id = reserva.IdReserva }, new { idReserva = reserva.IdReserva });
    }

    [HttpPut("{id:long}")]
    [RequierePermiso("ventas.crear")]
    public async Task<IActionResult> Actualizar(long id, ReservaRequest request, CancellationToken cancellationToken)
    {
        var validacion = await ValidarRequest(request, id, cancellationToken);
        if (validacion is not null) return validacion;

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        await ReservaVigencia.MarcarVencidasAsync(db, DateTime.UtcNow, cancellationToken);
        var reserva = await db.Reservas.SingleOrDefaultAsync(x => x.IdReserva == id, cancellationToken);
        if (reserva is null) return NotFound();
        if (reserva.Estado == EstadoReserva.CONVERTIDA_VENTA)
            return Conflict(new { mensaje = "La reserva ya fue convertida en venta y no puede modificarse." });
        if (reserva.Estado == EstadoReserva.VENCIDA && EstadosQueReservanStock.Contains(request.Estado))
            return Conflict(new { mensaje = "La reserva está vencida. Cree una nueva reserva para volver a apartar stock." });

        if (EstadosQueReservanStock.Contains(request.Estado))
        {
            var disponibilidad = await ValidarDisponibilidad(request.Detalles, id, cancellationToken);
            if (disponibilidad is not null) return Conflict(new { mensaje = disponibilidad });
        }

        reserva.IdCliente = request.IdCliente;
        reserva.FechaReserva = request.FechaReserva.UtcDateTime;
        reserva.FechaVencimiento = request.FechaVencimiento.UtcDateTime;
        reserva.Estado = request.Estado;
        reserva.Observaciones = request.Observaciones?.Trim();
        db.DetallesReserva.RemoveRange(db.DetallesReserva.Where(x => x.IdReserva == id));
        await db.SaveChangesAsync(cancellationToken);
        await GuardarDetalles(id, request.Detalles, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return NoContent();
    }

    private async Task<IActionResult?> ValidarRequest(ReservaRequest request, long? idReserva, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.Estado))
            return BadRequest(new { mensaje = "El estado de la reserva no es válido." });
        if (request.FechaVencimiento <= request.FechaReserva)
            return BadRequest(new { mensaje = "La fecha de vencimiento debe ser posterior a la fecha de reserva." });
        if (request.Detalles is null || request.Detalles.Count == 0 || request.Detalles.Any(x => x.Cantidad < 1))
            return BadRequest(new { mensaje = "La reserva debe incluir prendas con cantidad mayor que cero." });
        if (request.Estado == EstadoReserva.CONVERTIDA_VENTA)
            return BadRequest(new { mensaje = "Las reservas convertidas en venta se registran desde el módulo de ventas." });
        if (ReservaVigencia.EstadosActivos.Contains(request.Estado) && request.FechaVencimiento <= DateTimeOffset.UtcNow)
            return BadRequest(new { mensaje = "Una reserva activa no puede tener una fecha de vencimiento pasada." });
        if (request.Observaciones?.Length > 500)
            return BadRequest(new { mensaje = "Las observaciones no pueden superar 500 caracteres." });
        if (!await db.Clientes.AnyAsync(x => x.IdCliente == request.IdCliente, cancellationToken))
            return BadRequest(new { mensaje = "No se encontró el cliente." });
        if (idReserva.HasValue && !await db.Reservas.AnyAsync(x => x.IdReserva == idReserva.Value, cancellationToken))
            return NotFound();

        var variantes = request.Detalles.Select(x => x.IdVariante).Distinct().ToArray();
        if (request.Detalles.Select(x => x.IdVariante).Distinct().Count() != request.Detalles.Count)
            return BadRequest(new { mensaje = "Cada variante debe aparecer una sola vez en la reserva." });
        if (await db.VariantesProducto.CountAsync(x => variantes.Contains(x.IdVariante) && x.Estado == EstadoRegistro.ACTIVO, cancellationToken) != variantes.Length)
            return BadRequest(new { mensaje = "Una o más variantes no existen o están inactivas." });
        return null;
    }

    private async Task<string?> ValidarDisponibilidad(List<ReservaDetalleRequest> detalles, long? excluirReserva, CancellationToken cancellationToken)
    {
        foreach (var linea in detalles)
        {
            var stock = await db.Inventarios.Where(x => x.IdVariante == linea.IdVariante).SumAsync(x => (int?)x.Stock, cancellationToken) ?? 0;
            var reservasQuery = ReservaVigencia.DetallesComprometidos(db, DateTime.UtcNow).Where(d => d.IdVariante == linea.IdVariante);
            if (excluirReserva.HasValue) reservasQuery = reservasQuery.Where(d => d.IdReserva != excluirReserva.Value);
            var reservado = await reservasQuery.SumAsync(d => (int?)d.Cantidad, cancellationToken) ?? 0;
            if (linea.Cantidad > stock - reservado)
                return $"No hay existencias disponibles suficientes para la variante {linea.IdVariante}.";
        }
        return null;
    }

    private async Task GuardarDetalles(long idReserva, List<ReservaDetalleRequest> detalles, CancellationToken cancellationToken)
    {
        var ids = detalles.Select(x => x.IdVariante).ToArray();
        var precios = await db.VariantesProducto.Where(x => ids.Contains(x.IdVariante))
            .ToDictionaryAsync(x => x.IdVariante, x => x.Precio, cancellationToken);
        db.DetallesReserva.AddRange(detalles.Select(x => new DetalleReserva
        {
            IdReserva = idReserva,
            IdVariante = x.IdVariante,
            Cantidad = x.Cantidad,
            PrecioUnitario = precios[x.IdVariante]
        }));
        await db.SaveChangesAsync(cancellationToken);
    }
}
