using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Servicios;

public class CategoriaService : ICategoriaService
{
    private readonly LeFilDbContext _db;

    public CategoriaService(LeFilDbContext db)
    {
        _db = db;
    }

    public async Task<List<Categoria>> ObtenerTodasAsync(CancellationToken cancellationToken)
    {
        return await _db.Categorias.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Categoria?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken)
    {
        return await _db.Categorias.AsNoTracking()
            .SingleOrDefaultAsync(x => x.IdCategoria == id, cancellationToken);
    }

    public async Task<ResultadoServicio<Categoria>> CrearAsync(CategoriaRequest request, CancellationToken cancellationToken)
    {
        var nombre = request.Nombre.Trim();
        var existe = await _db.Categorias.AnyAsync(x => x.Nombre.ToLower() == nombre.ToLower(), cancellationToken);
        if (existe)
        {
            return ResultadoServicio<Categoria>.Error("Ya existe una categoría con ese nombre.", conflicto: true);
        }

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim(),
            Estado = request.Estado
        };

        _db.Categorias.Add(categoria);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultadoServicio<Categoria>.Error("No se pudo guardar la categoría.", conflicto: true);
        }

        return ResultadoServicio<Categoria>.Ok(categoria);
    }

    public async Task<ResultadoServicio<bool>> ActualizarAsync(long id, CategoriaRequest request, CancellationToken cancellationToken)
    {
        var categoria = await _db.Categorias.SingleOrDefaultAsync(x => x.IdCategoria == id, cancellationToken);
        if (categoria == null)
        {
            return ResultadoServicio<bool>.NoEncontradoResultado("No se encontró la categoría.");
        }

        var nombre = request.Nombre.Trim();
        var duplicada = await _db.Categorias.AnyAsync(x => x.Nombre.ToLower() == nombre.ToLower() && x.IdCategoria != id, cancellationToken);
        if (duplicada)
        {
            return ResultadoServicio<bool>.Error("Ya existe otra categoría con ese nombre.", conflicto: true);
        }

        categoria.Nombre = nombre;
        categoria.Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim();
        categoria.Estado = request.Estado;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultadoServicio<bool>.Error("No se pudo actualizar la categoría.", conflicto: true);
        }

        return ResultadoServicio<bool>.Ok(true);
    }

    public async Task<ResultadoServicio<bool>> EliminarAsync(long id, CancellationToken cancellationToken)
    {
        var categoria = await _db.Categorias.SingleOrDefaultAsync(x => x.IdCategoria == id, cancellationToken);
        if (categoria == null)
        {
            return ResultadoServicio<bool>.NoEncontradoResultado("No se encontró la categoría.");
        }

        _db.Categorias.Remove(categoria);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultadoServicio<bool>.Error("No se puede eliminar la categoría porque tiene productos asociados.", conflicto: true);
        }

        return ResultadoServicio<bool>.Ok(true);
    }
}
