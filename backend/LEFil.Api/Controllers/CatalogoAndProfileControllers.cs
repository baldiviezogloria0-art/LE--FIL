using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Controllers;

[ApiController]
[Route("api/catalogo/productos")]
public class CatalogoController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public CatalogoController(LeFilDbContext db) => _db = db;

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetProducts(CancellationToken cancellationToken)
    {
        var products = await _db.Productos.AsNoTracking()
            .Where(p => p.Estado == EstadoRegistro.ACTIVO)
            .OrderBy(p => p.Nombre)
            .Take(200)
            .Select(p => new
            {
                p.IdProducto,
                p.Nombre,
                p.Descripcion,
                p.PublicoObjetivo,
                Categoria = _db.Categorias.Where(c => c.IdCategoria == p.IdCategoria).Select(c => c.Nombre).FirstOrDefault(),
                Marca = _db.Marcas.Where(m => m.IdMarca == p.IdMarca).Select(m => m.Nombre).FirstOrDefault(),
                Imagenes = _db.ImagenesProducto.Where(i => i.IdProducto == p.IdProducto)
                    .Select(i => new { i.UrlImagen, i.TextoAlternativo, i.EsPrincipal }).ToList(),
                Variantes = (from v in _db.VariantesProducto
                             join t in _db.Tallas on v.IdTalla equals t.IdTalla
                             join c in _db.Colores on v.IdColor equals c.IdColor
                             where v.IdProducto == p.IdProducto && v.Estado == EstadoRegistro.ACTIVO
                             select new { v.IdVariante, v.Sku, Talla = t.Codigo, Color = c.Nombre, v.Precio, v.Procedencia })
                    .ToList()
            }).ToListAsync(cancellationToken);
        return Ok(products);
    }
}

[ApiController]
[Route("api/clientes/mi-perfil")]
[Authorize]
public class MiPerfilController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public MiPerfilController(LeFilDbContext db) => _db = db;

    [HttpPut]
    public async Task<IActionResult> Update(LEFil.Api.Dtos.ActualizarPerfilRequest request, CancellationToken cancellationToken)
    {
        if (!long.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId)) return Unauthorized();
        var user = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == userId, cancellationToken);
        var customer = await _db.Clientes.SingleOrDefaultAsync(x => x.IdUsuario == userId, cancellationToken);
        if (user is null || customer is null) return NotFound(new { mensaje = "No se encontró el perfil." });
        user.Nombres = request.Nombres.Trim();
        user.Apellidos = request.Apellidos.Trim();
        user.Telefono = request.Telefono?.Trim();
        customer.DocumentoIdentidad = request.DocumentoIdentidad?.Trim();
        customer.FechaNacimiento = request.FechaNacimiento;
        customer.Observaciones = request.Observaciones?.Trim();
        try { await _db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { mensaje = "No se pudo actualizar el perfil. Revisa el documento de identidad." }); }
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        if (!long.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var userId))
            return Unauthorized();
        var profile = await (from c in _db.Clientes.AsNoTracking()
                             join u in _db.Usuarios.AsNoTracking() on c.IdUsuario equals u.IdUsuario
                             where c.IdUsuario == userId
                             select new { c.IdCliente, u.Nombres, u.Apellidos, u.Correo, u.Telefono, c.DocumentoIdentidad, c.FechaNacimiento, c.Observaciones })
            .SingleOrDefaultAsync(cancellationToken);
        return profile is null ? NotFound(new { mensaje = "No se encontró el perfil." }) : Ok(profile);
    }
}

[ApiController]
[Route("api/admin/usuarios")]
[Authorize(Roles = "ADMINISTRADOR")]
public class UsuariosController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public UsuariosController(LeFilDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var users = await (from u in _db.Usuarios.AsNoTracking()
                           join r in _db.Roles.AsNoTracking() on u.IdRol equals r.IdRol
                           orderby u.Nombres
                           select new { u.IdUsuario, u.Nombres, u.Apellidos, u.Correo, u.Telefono, u.Estado, Rol = r.Nombre })
            .Take(200).ToListAsync(cancellationToken);
        return Ok(users);
    }
}


