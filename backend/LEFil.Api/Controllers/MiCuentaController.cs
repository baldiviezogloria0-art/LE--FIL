using System.Security.Claims;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/mi")]
[Authorize(Roles = "CLIENTE")]
public sealed class MiCuentaController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public MiCuentaController(LeFilDbContext db)
    {
        _db = db;
    }


    [HttpGet("favoritos")]
    public async Task<IActionResult> Favorites(CancellationToken cancellationToken)
    {
        var customerId = await CurrentCustomerId(cancellationToken);
        if (customerId is null) return Unauthorized();
        return Ok(await _db.Favoritos.AsNoTracking().Where(x => x.IdCliente == customerId)
            .Join(_db.Productos.AsNoTracking(), f => f.IdProducto, p => p.IdProducto,
                (f, p) => new { f.IdFavorito, f.FechaAgregado, p.IdProducto, p.Nombre, p.Descripcion })
            .ToListAsync(cancellationToken));
    }

    [HttpPost("favoritos/{idProducto:int}")]
    public async Task<IActionResult> AddFavorite(int idProducto, CancellationToken cancellationToken)
    {
        var customerId = await CurrentCustomerId(cancellationToken);
        if (customerId is null) return Unauthorized();
        if (!await _db.Productos.AnyAsync(x => x.IdProducto == idProducto && x.Estado == "ACTIVO", cancellationToken)) return NotFound();
        if (await _db.Favoritos.AnyAsync(x => x.IdCliente == customerId && x.IdProducto == idProducto, cancellationToken))
            return Conflict(new { mensaje = "El producto ya está en favoritos." });
        var favorite = new Favorito { IdCliente = customerId.Value, IdProducto = idProducto, FechaAgregado = DateTime.UtcNow };
        _db.Favoritos.Add(favorite);
        await _db.SaveChangesAsync(cancellationToken);
        return Created($"/api/mi/favoritos/{idProducto}", favorite);
    }

    [HttpDelete("favoritos/{idProducto:int}")]
    public async Task<IActionResult> RemoveFavorite(int idProducto, CancellationToken cancellationToken)
    {
        var customerId = await CurrentCustomerId(cancellationToken);
        if (customerId is null) return Unauthorized();
        var favorite = await _db.Favoritos.SingleOrDefaultAsync(x => x.IdCliente == customerId && x.IdProducto == idProducto, cancellationToken);
        if (favorite is null) return NotFound();
        _db.Favoritos.Remove(favorite);
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("resenas")]
    public async Task<IActionResult> Reviews(CancellationToken cancellationToken)
    {
        var customerId = await CurrentCustomerId(cancellationToken);
        if (customerId is null) return Unauthorized();
        return Ok(await _db.Resenas.AsNoTracking().Where(x => x.IdCliente == customerId)
            .Join(_db.Productos.AsNoTracking(), r => r.IdProducto, p => p.IdProducto,
                (r, p) => new { r.IdResena, r.IdProducto, Producto = p.Nombre, r.Calificacion, r.Comentario, r.FechaResena, r.Estado })
            .OrderByDescending(x => x.FechaResena).ToListAsync(cancellationToken));
    }

    [HttpPost("resenas")]
    public async Task<IActionResult> AddReview(CrearResenaRequest request, CancellationToken cancellationToken)
    {
        var customerId = await CurrentCustomerId(cancellationToken);
        if (customerId is null) return Unauthorized();
        var hasPurchased = await _db.DetalleVentas.Join(_db.Ventas, d => d.IdVenta, v => v.IdVenta,
                (d, v) => new { d.IdVariante, v.IdCliente, v.Estado })
            .Join(_db.VarianteProductos, x => x.IdVariante, v => v.IdVariante,
                (x, v) => new { x.IdCliente, x.Estado, v.IdProducto })
            .AnyAsync(x => x.IdCliente == customerId && x.IdProducto == request.IdProducto && x.Estado != "ANULADA", cancellationToken);
        if (!hasPurchased) return Conflict(new { mensaje = "Solo puedes reseñar productos que compraste." });
        if (await _db.Resenas.AnyAsync(x => x.IdCliente == customerId && x.IdProducto == request.IdProducto, cancellationToken))
            return Conflict(new { mensaje = "Ya escribiste una reseña para este producto." });
        var review = new Resena
        {
            IdCliente = customerId.Value, IdProducto = request.IdProducto,
            Calificacion = request.Calificacion, Comentario = request.Comentario?.Trim(),
            FechaResena = DateTime.UtcNow, Estado = "PUBLICADA"
        };
        _db.Resenas.Add(review);
        await _db.SaveChangesAsync(cancellationToken);
        return Created($"/api/mi/resenas/{review.IdResena}", review);
    }

    private async Task<int?> CurrentCustomerId(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return null;
        return await _db.Clientes.Where(x => x.IdUsuario == userId)
            .Select(x => (int?)x.IdCliente).SingleOrDefaultAsync(cancellationToken);
    }
}
