using LEFil.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/auditoria/inventario")]
[Authorize(Roles = "ADMINISTRADOR,VENDEDOR")]
public sealed class AuditoriaController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public AuditoriaController(LeFilDbContext db)
    {
        _db = db;
    }


    [HttpGet("movimientos")]
    public async Task<IActionResult> Movements(CancellationToken cancellationToken) =>
        Ok(await _db.MovimientoInventarios.AsNoTracking().OrderByDescending(x => x.FechaMovimiento).Take(500).ToListAsync(cancellationToken));

    [HttpGet("kardex")]
    public async Task<IActionResult> Kardex(CancellationToken cancellationToken) =>
        Ok(await _db.KardexInventarios.AsNoTracking().OrderByDescending(x => x.FechaRegistro).Take(500).ToListAsync(cancellationToken));

    [HttpGet("operaciones")]
    public async Task<IActionResult> Operations(CancellationToken cancellationToken) =>
        Ok(await _db.ControlOperacionInventarios.AsNoTracking().OrderByDescending(x => x.FechaProcesamiento).Take(500).ToListAsync(cancellationToken));
}
