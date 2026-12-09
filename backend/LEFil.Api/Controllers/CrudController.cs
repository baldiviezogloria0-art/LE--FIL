using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

// Esta clase comparte las operaciones simples para las tablas de administración.
public abstract class CrudController<TEntity> : ControllerBase where TEntity : class
{
    protected readonly LeFilDbContext Db;
    protected CrudController(LeFilDbContext db) => Db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await Db.Set<TEntity>().AsNoTracking().Take(200).ToListAsync(cancellationToken));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        return item is null ? NotFound(new { mensaje = "No se encontró el registro." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TEntity item, CancellationToken cancellationToken)
    {
        Db.Set<TEntity>().Add(item);
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se pudo guardar. Revisa los datos y sus relaciones." }); }
        var key = Db.Entry(item).Metadata.FindPrimaryKey()!.Properties.Single();
        var id = Convert.ToInt64(Db.Entry(item).Property(key.Name).CurrentValue);
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, TEntity request, CancellationToken cancellationToken)
    {
        var current = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        if (current is null) return NotFound(new { mensaje = "No se encontró el registro." });
        var key = Db.Entry(current).Metadata.FindPrimaryKey()!.Properties.Single();
        Db.Entry(current).CurrentValues.SetValues(request);
        Db.Entry(current).Property(key.Name).CurrentValue = id;
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se pudo actualizar. Revisa los datos." }); }
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var item = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        if (item is null) return NotFound(new { mensaje = "No se encontró el registro." });
        Db.Remove(item);
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se puede borrar porque otros datos dependen de este registro." }); }
        return NoContent();
    }
}
