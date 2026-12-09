using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/admin/categorias")]
[Authorize]
[RequierePermiso("catalogo.editar")]
public class CategoriasAdminController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public CategoriasAdminController(LeFilDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categorias = await _db.Categorias.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .ToListAsync(cancellationToken);

        return Ok(categorias);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var categoria = await _db.Categorias.AsNoTracking().SingleOrDefaultAsync(x => x.IdCategoria == id, cancellationToken);
        if (categoria == null)
        {
            return NotFound(new { mensaje = "No se encontró la categoría." });
        }

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoriaRequest request, CancellationToken cancellationToken)
    {
        var nombre = request.Nombre.Trim();
        var existe = await _db.Categorias.AnyAsync(x => x.Nombre.ToLower() == nombre.ToLower(), cancellationToken);
        if (existe)
        {
            return Conflict(new { mensaje = "Ya existe una categoría con ese nombre." });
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
            return Conflict(new { mensaje = "No se pudo guardar la categoría." });
        }

        return CreatedAtAction(nameof(GetById), new { id = categoria.IdCategoria }, categoria);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, CategoriaRequest request, CancellationToken cancellationToken)
    {
        var categoria = await _db.Categorias.SingleOrDefaultAsync(x => x.IdCategoria == id, cancellationToken);
        if (categoria == null)
        {
            return NotFound(new { mensaje = "No se encontró la categoría." });
        }

        var nombre = request.Nombre.Trim();
        var duplicada = await _db.Categorias.AnyAsync(x => x.Nombre.ToLower() == nombre.ToLower() && x.IdCategoria != id, cancellationToken);
        if (duplicada)
        {
            return Conflict(new { mensaje = "Ya existe otra categoría con ese nombre." });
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
            return Conflict(new { mensaje = "No se pudo actualizar la categoría." });
        }

        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var categoria = await _db.Categorias.SingleOrDefaultAsync(x => x.IdCategoria == id, cancellationToken);
        if (categoria == null)
        {
            return NotFound(new { mensaje = "No se encontró la categoría." });
        }

        _db.Categorias.Remove(categoria);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se puede eliminar la categoría porque tiene productos asociados." });
        }

        return NoContent();
    }
}

[ApiController]
[Route("api/admin/productos")]
[Authorize]
[RequierePermiso("catalogo.editar")]
public class ProductosAdminController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public ProductosAdminController(LeFilDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var productos = await (from p in _db.Productos.AsNoTracking()
                               join c in _db.Categorias.AsNoTracking() on p.IdCategoria equals c.IdCategoria
                               join m in _db.Marcas.AsNoTracking() on p.IdMarca equals m.IdMarca into marcas
                               from m in marcas.DefaultIfEmpty()
                               orderby p.Nombre
                               select new
                               {
                                   p.IdProducto,
                                   p.Nombre,
                                   p.Descripcion,
                                   p.PublicoObjetivo,
                                   p.Estado,
                                   p.IdCategoria,
                                   Categoria = c.Nombre,
                                   p.IdMarca,
                                   Marca = m != null ? m.Nombre : null
                               }).Take(200).ToListAsync(cancellationToken);

        return Ok(productos);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var producto = await (from p in _db.Productos.AsNoTracking()
                              join c in _db.Categorias.AsNoTracking() on p.IdCategoria equals c.IdCategoria
                              join m in _db.Marcas.AsNoTracking() on p.IdMarca equals m.IdMarca into marcas
                              from m in marcas.DefaultIfEmpty()
                              where p.IdProducto == id
                              select new
                              {
                                  p.IdProducto,
                                  p.Nombre,
                                  p.Descripcion,
                                  p.PublicoObjetivo,
                                  p.Estado,
                                  p.IdCategoria,
                                  Categoria = c.Nombre,
                                  p.IdMarca,
                                  Marca = m != null ? m.Nombre : null
                              }).SingleOrDefaultAsync(cancellationToken);

        if (producto == null)
        {
            return NotFound(new { mensaje = "No se encontró el producto." });
        }

        return Ok(producto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductoRequest request, CancellationToken cancellationToken)
    {
        var validacion = await ValidarProductoAsync(request, cancellationToken);
        if (validacion != null)
        {
            return BadRequest(new { mensaje = validacion });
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
            return Conflict(new { mensaje = "No se pudo guardar el producto. Revisa los datos." });
        }

        return CreatedAtAction(nameof(GetById), new { id = producto.IdProducto }, producto);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, ProductoRequest request, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.SingleOrDefaultAsync(x => x.IdProducto == id, cancellationToken);
        if (producto == null)
        {
            return NotFound(new { mensaje = "No se encontró el producto." });
        }

        var validacion = await ValidarProductoAsync(request, cancellationToken);
        if (validacion != null)
        {
            return BadRequest(new { mensaje = validacion });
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
            return Conflict(new { mensaje = "No se pudo actualizar el producto. Revisa los datos." });
        }

        return NoContent();
    }

    [HttpPut("{id:long}/estado")]
    public async Task<IActionResult> CambiarEstado(long id, CambiarEstadoProductoRequest request, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.SingleOrDefaultAsync(x => x.IdProducto == id, cancellationToken);
        if (producto == null)
        {
            return NotFound(new { mensaje = "No se encontró el producto." });
        }

        producto.Estado = request.Estado;
        await _db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.SingleOrDefaultAsync(x => x.IdProducto == id, cancellationToken);
        if (producto == null)
        {
            return NotFound(new { mensaje = "No se encontró el producto." });
        }

        _db.Productos.Remove(producto);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se puede eliminar el producto porque tiene variantes u otros registros asociados." });
        }

        return NoContent();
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

[ApiController]
[Route("api/admin/variantes")]
[Authorize]
[RequierePermiso("catalogo.editar")]
public class VariantesAdminController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public VariantesAdminController(LeFilDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var variantes = await _db.VariantesProducto.AsNoTracking()
            .OrderByDescending(x => x.IdVariante)
            .Take(200)
            .ToListAsync(cancellationToken);
        return Ok(variantes);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var variante = await _db.VariantesProducto.AsNoTracking().SingleOrDefaultAsync(x => x.IdVariante == id, cancellationToken);
        if (variante == null)
        {
            return NotFound(new { mensaje = "No se encontró la variante." });
        }

        return Ok(variante);
    }

    [HttpPost]
    public async Task<IActionResult> Create(VarianteProductoRequest request, CancellationToken cancellationToken)
    {
        var error = await ValidarAsync(request, null, cancellationToken);
        if (error != null)
        {
            return BadRequest(new { mensaje = error });
        }

        var variante = new VarianteProducto
        {
            IdProducto = request.IdProducto,
            IdTalla = request.IdTalla,
            IdColor = request.IdColor,
            Sku = request.Sku.Trim(),
            Precio = request.Precio,
            Costo = request.Costo,
            Procedencia = request.Procedencia,
            Estado = request.Estado
        };

        _db.VariantesProducto.Add(variante);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo guardar la variante. Revisa SKU, producto, talla y color." });
        }

        return CreatedAtAction(nameof(GetById), new { id = variante.IdVariante }, variante);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, VarianteProductoRequest request, CancellationToken cancellationToken)
    {
        var variante = await _db.VariantesProducto.SingleOrDefaultAsync(x => x.IdVariante == id, cancellationToken);
        if (variante == null)
        {
            return NotFound(new { mensaje = "No se encontró la variante." });
        }

        var error = await ValidarAsync(request, id, cancellationToken);
        if (error != null)
        {
            return BadRequest(new { mensaje = error });
        }

        variante.IdProducto = request.IdProducto;
        variante.IdTalla = request.IdTalla;
        variante.IdColor = request.IdColor;
        variante.Sku = request.Sku.Trim();
        variante.Precio = request.Precio;
        variante.Costo = request.Costo;
        variante.Procedencia = request.Procedencia;
        variante.Estado = request.Estado;

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar la variante. Revisa los datos." });
        }

        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var variante = await _db.VariantesProducto.SingleOrDefaultAsync(x => x.IdVariante == id, cancellationToken);
        if (variante == null)
        {
            return NotFound(new { mensaje = "No se encontró la variante." });
        }

        _db.VariantesProducto.Remove(variante);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se puede eliminar la variante porque tiene registros asociados." });
        }

        return NoContent();
    }

    private async Task<string?> ValidarAsync(VarianteProductoRequest request, long? idActual, CancellationToken cancellationToken)
    {
        if (request.Precio < 0)
        {
            return "El precio no puede ser negativo.";
        }

        if (request.Costo < 0)
        {
            return "El costo no puede ser negativo.";
        }

        var productoExiste = await _db.Productos.AnyAsync(x => x.IdProducto == request.IdProducto, cancellationToken);
        if (!productoExiste)
        {
            return "El producto seleccionado no existe.";
        }

        var tallaExiste = await _db.Tallas.AnyAsync(x => x.IdTalla == request.IdTalla, cancellationToken);
        if (!tallaExiste)
        {
            return "La talla seleccionada no existe.";
        }

        var colorExiste = await _db.Colores.AnyAsync(x => x.IdColor == request.IdColor, cancellationToken);
        if (!colorExiste)
        {
            return "El color seleccionado no existe.";
        }

        var sku = request.Sku.Trim();
        var skuDuplicado = await _db.VariantesProducto.AnyAsync(x => x.Sku == sku && (!idActual.HasValue || x.IdVariante != idActual.Value), cancellationToken);
        if (skuDuplicado)
        {
            return "Ya existe una variante con ese SKU.";
        }

        return null;
    }
}
