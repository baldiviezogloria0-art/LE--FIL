using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Servicios;

public class ProductoService : IProductoService
{
    private readonly LeFilDbContext _db;

    public ProductoService(LeFilDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductoResumenDto>> ObtenerTodosAsync(CancellationToken cancellationToken)
    {
        return await (from p in _db.Productos.AsNoTracking()
                      join c in _db.Categorias.AsNoTracking() on p.IdCategoria equals c.IdCategoria
                      join m in _db.Marcas.AsNoTracking() on p.IdMarca equals m.IdMarca into marcas
                      from m in marcas.DefaultIfEmpty()
                      orderby p.Nombre
                      select new ProductoResumenDto
                      {
                          IdProducto = p.IdProducto,
                          Nombre = p.Nombre,
                          Descripcion = p.Descripcion,
                          PublicoObjetivo = p.PublicoObjetivo,
                          Estado = p.Estado,
                          IdCategoria = p.IdCategoria,
                          Categoria = c.Nombre,
                          IdMarca = p.IdMarca,
                          Marca = m != null ? m.Nombre : null
                      }).Take(200).ToListAsync(cancellationToken);
    }

    public async Task<ProductoResumenDto?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken)
    {
        return await (from p in _db.Productos.AsNoTracking()
                      join c in _db.Categorias.AsNoTracking() on p.IdCategoria equals c.IdCategoria
                      join m in _db.Marcas.AsNoTracking() on p.IdMarca equals m.IdMarca into marcas
                      from m in marcas.DefaultIfEmpty()
                      where p.IdProducto == id
                      select new ProductoResumenDto
                      {
                          IdProducto = p.IdProducto,
                          Nombre = p.Nombre,
                          Descripcion = p.Descripcion,
                          PublicoObjetivo = p.PublicoObjetivo,
                          Estado = p.Estado,
                          IdCategoria = p.IdCategoria,
                          Categoria = c.Nombre,
                          IdMarca = p.IdMarca,
                          Marca = m != null ? m.Nombre : null
                      }).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<ResultadoServicio<Producto>> CrearAsync(ProductoRequest request, CancellationToken cancellationToken)
    {
        var validacion = await ValidarProductoAsync(request, cancellationToken);
        if (validacion != null)
        {
            return ResultadoServicio<Producto>.Error(validacion);
        }

        var producto = new Producto
        {
            IdCategoria = request.IdCategoria,
            IdMarca = request.IdMarca,
            Nombre = request.Nombre.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim(),
            PublicoObjetivo = request.PublicoObjetivo,
            Estado = request.Estado
        };

        _db.Productos.Add(producto);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultadoServicio<Producto>.Error("No se pudo guardar el producto. Revisa los datos.", conflicto: true);
        }

        return ResultadoServicio<Producto>.Ok(producto);
    }

    public async Task<ResultadoServicio<bool>> ActualizarAsync(long id, ProductoRequest request, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.SingleOrDefaultAsync(x => x.IdProducto == id, cancellationToken);
        if (producto == null)
        {
            return ResultadoServicio<bool>.NoEncontradoResultado("No se encontró el producto.");
        }

        var validacion = await ValidarProductoAsync(request, cancellationToken);
        if (validacion != null)
        {
            return ResultadoServicio<bool>.Error(validacion);
        }

        producto.IdCategoria = request.IdCategoria;
        producto.IdMarca = request.IdMarca;
        producto.Nombre = request.Nombre.Trim();
        producto.Descripcion = string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim();
        producto.PublicoObjetivo = request.PublicoObjetivo;
        producto.Estado = request.Estado;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultadoServicio<bool>.Error("No se pudo actualizar el producto. Revisa los datos.", conflicto: true);
        }

        return ResultadoServicio<bool>.Ok(true);
    }

    public async Task<ResultadoServicio<bool>> CambiarEstadoAsync(long id, CambiarEstadoProductoRequest request, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.SingleOrDefaultAsync(x => x.IdProducto == id, cancellationToken);
        if (producto == null)
        {
            return ResultadoServicio<bool>.NoEncontradoResultado("No se encontró el producto.");
        }

        producto.Estado = request.Estado;
        await _db.SaveChangesAsync(cancellationToken);
        return ResultadoServicio<bool>.Ok(true);
    }

    public async Task<ResultadoServicio<bool>> EliminarAsync(long id, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.SingleOrDefaultAsync(x => x.IdProducto == id, cancellationToken);
        if (producto == null)
        {
            return ResultadoServicio<bool>.NoEncontradoResultado("No se encontró el producto.");
        }

        _db.Productos.Remove(producto);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return ResultadoServicio<bool>.Error("No se puede eliminar el producto porque tiene variantes u otros registros asociados.", conflicto: true);
        }

        return ResultadoServicio<bool>.Ok(true);
    }

    private async Task<string?> ValidarProductoAsync(ProductoRequest request, CancellationToken cancellationToken)
    {
        var categoriaExiste = await _db.Categorias.AnyAsync(x => x.IdCategoria == request.IdCategoria, cancellationToken);
        if (!categoriaExiste)
        {
            return "La categoría seleccionada no existe.";
        }

        var marcaExiste = await _db.Marcas.AnyAsync(x => x.IdMarca == request.IdMarca, cancellationToken);
        if (!marcaExiste)
        {
            return "La marca seleccionada no existe.";
        }

        return null;
    }
}
