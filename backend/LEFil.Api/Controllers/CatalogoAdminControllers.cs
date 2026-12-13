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
    private readonly ICategoriaService _categoriaService;

    public CategoriasAdminController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categorias = await _categoriaService.ObtenerTodasAsync(cancellationToken);
        return Ok(categorias);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var categoria = await _categoriaService.ObtenerPorIdAsync(id, cancellationToken);
        if (categoria == null)
        {
            return NotFound(new { mensaje = "No se encontró la categoría." });
        }

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoriaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _categoriaService.CrearAsync(request, cancellationToken);

        if (!resultado.Exito)
        {
            return resultado.Conflicto
                ? Conflict(new { mensaje = resultado.Mensaje })
                : BadRequest(new { mensaje = resultado.Mensaje });
        }

        return CreatedAtAction(nameof(GetById), new { id = resultado.Dato!.IdCategoria }, resultado.Dato);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, CategoriaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _categoriaService.ActualizarAsync(id, request, cancellationToken);

        if (resultado.Exito)
        {
            return NoContent();
        }

        if (resultado.NoEncontrado)
        {
            return NotFound(new { mensaje = resultado.Mensaje });
        }

        return resultado.Conflicto
            ? Conflict(new { mensaje = resultado.Mensaje })
            : BadRequest(new { mensaje = resultado.Mensaje });
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var resultado = await _categoriaService.EliminarAsync(id, cancellationToken);

        if (resultado.Exito)
        {
            return NoContent();
        }

        if (resultado.NoEncontrado)
        {
            return NotFound(new { mensaje = resultado.Mensaje });
        }

        return resultado.Conflicto
            ? Conflict(new { mensaje = resultado.Mensaje })
            : BadRequest(new { mensaje = resultado.Mensaje });
    }
}

[ApiController]
[Route("api/admin/productos")]
[Authorize]
[RequierePermiso("catalogo.editar")]
public class ProductosAdminController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosAdminController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var productos = await _productoService.ObtenerTodosAsync(cancellationToken);
        return Ok(productos);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id, cancellationToken);
        if (producto == null)
        {
            return NotFound(new { mensaje = "No se encontró el producto." });
        }

        return Ok(producto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductoRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _productoService.CrearAsync(request, cancellationToken);

        if (!resultado.Exito)
        {
            return resultado.Conflicto
                ? Conflict(new { mensaje = resultado.Mensaje })
                : BadRequest(new { mensaje = resultado.Mensaje });
        }

        return CreatedAtAction(nameof(GetById), new { id = resultado.Dato!.IdProducto }, resultado.Dato);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, ProductoRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _productoService.ActualizarAsync(id, request, cancellationToken);

        if (resultado.Exito)
        {
            return NoContent();
        }

        if (resultado.NoEncontrado)
        {
            return NotFound(new { mensaje = resultado.Mensaje });
        }

        return resultado.Conflicto
            ? Conflict(new { mensaje = resultado.Mensaje })
            : BadRequest(new { mensaje = resultado.Mensaje });
    }

    [HttpPut("{id:long}/estado")]
    public async Task<IActionResult> CambiarEstado(long id, CambiarEstadoProductoRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _productoService.CambiarEstadoAsync(id, request, cancellationToken);

        if (resultado.Exito)
        {
            return NoContent();
        }

        if (resultado.NoEncontrado)
        {
            return NotFound(new { mensaje = resultado.Mensaje });
        }

        return resultado.Conflicto
            ? Conflict(new { mensaje = resultado.Mensaje })
            : BadRequest(new { mensaje = resultado.Mensaje });
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var resultado = await _productoService.EliminarAsync(id, cancellationToken);

        if (resultado.Exito)
        {
            return NoContent();
        }

        if (resultado.NoEncontrado)
        {
            return NotFound(new { mensaje = resultado.Mensaje });
        }

        return resultado.Conflicto
            ? Conflict(new { mensaje = resultado.Mensaje })
            : BadRequest(new { mensaje = resultado.Mensaje });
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
