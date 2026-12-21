using LEFil.Api.Data;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

// Clase base para operaciones CRUD sencillas de tablas administrativas.
// La lectura depende del permiso de clase (RequierePermiso). Las escrituras requieren
// un permiso propio declarado en PermisoEscritura. Si una tabla no lo declara, la escritura
// genérica queda bloqueada: las tablas operativas (reservas, ventas, pagos, inventario, compras)
// solo pueden modificarse por sus controladores operativos, que validan stock y transacciones.
public abstract class CrudController<TEntity> : ControllerBase where TEntity : class
{
    protected readonly LeFilDbContext Db;
    protected CrudController(LeFilDbContext db) => Db = db;

    // Código de permiso que habilita POST, PUT y DELETE. Null = escritura genérica no permitida.
    protected virtual string? PermisoEscritura => null;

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
        var denegado = await VerificarEscrituraAsync(cancellationToken);
        if (denegado is not null) return denegado;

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
        var denegado = await VerificarEscrituraAsync(cancellationToken);
        if (denegado is not null) return denegado;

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
        var denegado = await VerificarEscrituraAsync(cancellationToken);
        if (denegado is not null) return denegado;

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

    // Devuelve null si la escritura está permitida; en otro caso, la respuesta de rechazo.
    protected async Task<IActionResult?> VerificarEscrituraAsync(CancellationToken cancellationToken)
    {
        if (PermisoEscritura is null)
        {
            return StatusCode(StatusCodes.Status405MethodNotAllowed,
                new { mensaje = "Esta tabla no admite escritura directa. Use la operación específica del módulo." });
        }

        var seguridad = HttpContext.RequestServices.GetRequiredService<SeguridadService>();
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        if (idUsuario is null)
        {
            return Unauthorized(new { mensaje = "El token no es válido." });
        }

        var esPersonal = await seguridad.EsRolPersonalAutorizadoAsync(idUsuario.Value, cancellationToken);
        var tiene = esPersonal && await seguridad.TienePermisoAsync(idUsuario.Value, PermisoEscritura, cancellationToken);
        if (!tiene)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensaje = "No tiene permisos para realizar esta acción." });
        }

        return null;
    }
}
