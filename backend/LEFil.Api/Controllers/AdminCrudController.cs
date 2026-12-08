using LEFil.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "ADMINISTRADOR")]
// Este controlador tiene las operaciones comunes para guardar, ver, editar y borrar.
public abstract class AdminCrudController<TEntity> : ControllerBase where TEntity : class
{
    protected LeFilDbContext Db { get; }

    protected AdminCrudController(LeFilDbContext db)
    {
        Db = db;
    }

    [HttpGet]
    public virtual async Task<ActionResult<IReadOnlyList<TEntity>>> GetAll(CancellationToken cancellationToken) =>
        await Db.Set<TEntity>().AsNoTracking().Take(200).ToListAsync(cancellationToken);

    [HttpGet("{id}")]
    public virtual async Task<ActionResult<TEntity>> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await Db.Set<TEntity>().FindAsync([ConvertKey(id)], cancellationToken);
        return item is null ? NotFound(new { mensaje = "No se encontró el registro." }) : item;
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> Create(TEntity item, CancellationToken cancellationToken)
    {
        Db.Set<TEntity>().Add(item);
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se pudo guardar. Revisa datos únicos y relaciones." }); }
        var key = Db.Entry(item).Metadata.FindPrimaryKey()!.Properties.Single();
        var id = Db.Entry(item).Property(key.Name).CurrentValue;
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    [HttpPut("{id}")]
    public virtual async Task<IActionResult> Update(long id, TEntity request, CancellationToken cancellationToken)
    {
        var existing = await Db.Set<TEntity>().FindAsync([ConvertKey(id)], cancellationToken);
        if (existing is null) return NotFound(new { mensaje = "No se encontró el registro." });
        var key = Db.Entry(existing).Metadata.FindPrimaryKey()!.Properties.Single();
        Db.Entry(existing).CurrentValues.SetValues(request);
        Db.Entry(existing).Property(key.Name).CurrentValue = ConvertKey(id);
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se pudo actualizar. Revisa datos únicos y relaciones." }); }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var item = await Db.Set<TEntity>().FindAsync([ConvertKey(id)], cancellationToken);
        if (item is null) return NotFound(new { mensaje = "No se encontró el registro." });
        Db.Remove(item);
        try { await Db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se puede eliminar porque otros registros dependen de este." }); }
        return NoContent();
    }

    private object ConvertKey(long id)
    {
        var keyType = Db.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey()!.Properties.Single().ClrType;
        return keyType == typeof(long) ? id : checked((int)id);
    }
}

public abstract class PublicCatalogCrudController<TEntity> : AdminCrudController<TEntity>
    where TEntity : class
{
    protected PublicCatalogCrudController(LeFilDbContext db) : base(db)
    {
    }

    [HttpGet]
    [AllowAnonymous]
    public override Task<ActionResult<IReadOnlyList<TEntity>>> GetAll(CancellationToken cancellationToken) =>
        base.GetAll(cancellationToken);

    [HttpGet("{id}")]
    [AllowAnonymous]
    public override Task<ActionResult<TEntity>> GetById(long id, CancellationToken cancellationToken) =>
        base.GetById(id, cancellationToken);
}
