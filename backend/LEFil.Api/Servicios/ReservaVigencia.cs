using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Servicios;

// Control de vencimiento de reservas sin tablas nuevas.
// Una reserva compromete stock solo si su estado es PENDIENTE o CONFIRMADA Y su FechaVencimiento
// aún no ha pasado. Las reservas vencidas se marcan con el estado VENCIDA (MarcarVencidasAsync),
// y todas las consultas de stock usan DetallesComprometidos, de modo que el stock se libera
// aunque el barrido aún no haya corrido.
public static class ReservaVigencia
{
    public static readonly EstadoReserva[] EstadosActivos = [EstadoReserva.PENDIENTE, EstadoReserva.CONFIRMADA];

    // Detalles de reservas que comprometen stock en el instante indicado (UTC).
    public static IQueryable<DetalleReserva> DetallesComprometidos(LeFilDbContext db, DateTime ahoraUtc) =>
        from detalle in db.DetallesReserva
        join reserva in db.Reservas on detalle.IdReserva equals reserva.IdReserva
        where EstadosActivos.Contains(reserva.Estado) && reserva.FechaVencimiento > ahoraUtc
        select detalle;

    // Marca como VENCIDA las reservas activas cuya fecha de vencimiento ya pasó. Es idempotente.
    // Debe ejecutarse dentro de la misma transacción serializable que la operación que depende del stock.
    public static async Task<int> MarcarVencidasAsync(LeFilDbContext db, DateTime ahoraUtc, CancellationToken cancellationToken)
    {
        var vencidas = await db.Reservas
            .Where(r => EstadosActivos.Contains(r.Estado) && r.FechaVencimiento <= ahoraUtc)
            .ToListAsync(cancellationToken);

        foreach (var reserva in vencidas)
        {
            reserva.Estado = EstadoReserva.VENCIDA;
        }

        if (vencidas.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        return vencidas.Count;
    }
}
