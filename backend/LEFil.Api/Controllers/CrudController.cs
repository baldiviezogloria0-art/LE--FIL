using LEFil.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

// Clase base para operaciones CRUD sencillas de tablas administrativas.
public abstract class CrudController<TEntity> : ControllerBase where TEntity : class
{
    protected readonly LeFilDbContext Db;
    protected CrudController(LeFilDbContext db) => Db = db;

    [HttpGet]
    public virtual async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var lista = await Db.Set<TEntity>().AsNoTracking().Take(200).ToListAsync(cancellationToken);
        return Ok(lista);
    }

    [HttpGet("{id:long}")]
    public virtual async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        if (item == null)
        {
            return NotFound(new { mensaje = "No se encontró el registro." });
        }

        return Ok(item);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Create(TEntity item, CancellationToken cancellationToken)
    {
        Db.Set<TEntity>().Add(item);

        try
        {
            await Db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo guardar. Revisa los datos y sus relaciones." });
        }

        var key = Db.Entry(item).Metadata.FindPrimaryKey();
        if (key == null || key.Properties.Count != 1)
        {
            return Ok(item);
        }

        var id = Convert.ToInt64(Db.Entry(item).Property(key.Properties[0].Name).CurrentValue);
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    [HttpPut("{id:long}")]
    public virtual async Task<IActionResult> Update(long id, TEntity request, CancellationToken cancellationToken)
    {
        var current = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        if (current == null)
        {
            return NotFound(new { mensaje = "No se encontró el registro." });
        }

        var key = Db.Entry(current).Metadata.FindPrimaryKey();
        if (key == null || key.Properties.Count != 1)
        {
            return BadRequest(new { mensaje = "Esta tabla requiere una operación específica." });
        }

        Db.Entry(current).CurrentValues.SetValues(request);
        Db.Entry(current).Property(key.Properties[0].Name).CurrentValue = id;

        try
        {
            await Db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar. Revisa los datos." });
        }

        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public virtual async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var item = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        if (item == null)
        {
            return NotFound(new { mensaje = "No se encontró el registro." });
        }

        Db.Remove(item);

        try
        {
            await Db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se puede borrar porque otros datos dependen de este registro." });
        }

        return NoContent();
    }
}
