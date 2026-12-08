using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/catalogo")]
[AllowAnonymous]
public sealed class CatalogoController : ControllerBase
{
    private readonly LeFilDbContext _db;

    public CatalogoController(LeFilDbContext db)
    {
        _db = db;
    }


    [HttpGet("productos")]
    public async Task<IActionResult> Products(CancellationToken cancellationToken)
    {
        var products = await _db.Productos.AsNoTracking().Where(x => x.Estado == "ACTIVO")
            .OrderBy(x => x.Nombre).Take(100).ToListAsync(cancellationToken);
        return Ok(await BuildDtos(products, cancellationToken));
    }

    [HttpGet("productos/{id:int}")]
    public async Task<IActionResult> Product(int id, CancellationToken cancellationToken)
    {
        var product = await _db.Productos.AsNoTracking().SingleOrDefaultAsync(x => x.IdProducto == id && x.Estado == "ACTIVO", cancellationToken);
        if (product is null) return NotFound();
        return Ok((await BuildDtos([product], cancellationToken)).Single());
    }

    private async Task<IReadOnlyList<ProductoCatalogoDto>> BuildDtos(
        List<Producto> products, CancellationToken cancellationToken)
    {
        if (products.Count == 0) return [];
        var productIds = products.Select(x => x.IdProducto).ToArray();
        var variants = await _db.VarianteProductos.AsNoTracking()
            .Where(x => productIds.Contains(x.IdProducto) && x.Estado == "ACTIVA").ToListAsync(cancellationToken);
        var images = await _db.ImagenProductos.AsNoTracking().Where(x => productIds.Contains(x.IdProducto))
            .OrderByDescending(x => x.EsPrincipal).ToListAsync(cancellationToken);
        var categories = await _db.Categorias.AsNoTracking().ToDictionaryAsync(x => x.IdCategoria, cancellationToken);
        var brands = await _db.Marcas.AsNoTracking().ToDictionaryAsync(x => x.IdMarca, cancellationToken);
        var result = new List<ProductoCatalogoDto>();
        foreach (var product in products)
        {
            var item = new ProductoCatalogoDto
            {
                IdProducto = product.IdProducto,
                Nombre = product.Nombre,
                Descripcion = product.Descripcion,
                PublicoObjetivo = product.PublicoObjetivo,
                Categoria = categories.GetValueOrDefault(product.IdCategoria)?.Nombre ?? "",
                Marca = brands.GetValueOrDefault(product.IdMarca)?.Nombre ?? ""
            };

            foreach (var variant in variants.Where(x => x.IdProducto == product.IdProducto))
            {
                item.Variantes.Add(new VarianteCatalogoDto
                {
                    IdVariante = variant.IdVariante,
                    Sku = variant.Sku,
                    Talla = variant.Talla,
                    Color = variant.Color,
                    Procedencia = variant.Procedencia,
                    Precio = variant.Precio
                });
            }

            item.Imagenes = images.Where(x => x.IdProducto == product.IdProducto)
                .Select(x => x.UrlImagen).ToList();
            result.Add(item);
        }
        return result;
    }
}
