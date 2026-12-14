using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/pagos")]
[Authorize]
public sealed class PagosOperacionesController : ControllerBase
{
    private readonly LeFilDbContext db;

    public PagosOperacionesController(LeFilDbContext db)
    {
        this.db = db;
    }

    [HttpGet("{id:long}")]
    [RequierePermiso("ventas.ver")]
    public async Task<IActionResult> Obtener(long id, CancellationToken cancellationToken)
    {
        var pago = await db.Pagos.AsNoTracking().SingleOrDefaultAsync(x => x.IdPago == id, cancellationToken);
        return pago is null ? NotFound() : Ok(pago);
    }

    [HttpPut("{id:long}")]
    [RequierePermiso("ventas.crear")]
    public async Task<IActionResult> Actualizar(long id, ActualizarPagoRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.Metodo) || !Enum.IsDefined(request.Estado))
            return BadRequest(new { mensaje = "El método o estado de pago no es válido." });
        if (request.Referencia?.Length > 100)
            return BadRequest(new { mensaje = "La referencia no puede superar 100 caracteres." });

        var pago = await db.Pagos.SingleOrDefaultAsync(x => x.IdPago == id, cancellationToken);
        if (pago is null) return NotFound();
        pago.Metodo = request.Metodo;
        pago.Estado = request.Estado;
        pago.Referencia = request.Referencia?.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
