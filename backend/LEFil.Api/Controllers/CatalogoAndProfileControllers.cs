using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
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
    public async Task<IActionResult> GetProducts([FromQuery] long? idCategoria, CancellationToken cancellationToken)
    {
        var consulta = _db.Productos.AsNoTracking()
            .Where(p => p.Estado == EstadoRegistro.ACTIVO);

        if (idCategoria.HasValue)
        {
            consulta = consulta.Where(p => p.IdCategoria == idCategoria.Value);
        }

        var productos = await consulta
            .OrderBy(p => p.Nombre)
            .Take(200)
            .Select(p => new
            {
                p.IdProducto,
                p.Nombre,
                p.Descripcion,
                p.PublicoObjetivo,
                p.IdCategoria,
                Categoria = _db.Categorias.Where(c => c.IdCategoria == p.IdCategoria).Select(c => c.Nombre).FirstOrDefault(),
                p.IdMarca,
                Marca = _db.Marcas.Where(m => m.IdMarca == p.IdMarca).Select(m => m.Nombre).FirstOrDefault(),
                Imagenes = _db.ImagenesProducto.Where(i => i.IdProducto == p.IdProducto)
                    .OrderByDescending(i => i.EsPrincipal)
                    .Select(i => new { i.UrlImagen, i.TextoAlternativo, i.EsPrincipal }).ToList(),
                Variantes = (from v in _db.VariantesProducto
                             join t in _db.Tallas on v.IdTalla equals t.IdTalla
                             join c in _db.Colores on v.IdColor equals c.IdColor
                             where v.IdProducto == p.IdProducto && v.Estado == EstadoRegistro.ACTIVO
                             let stockTotal = _db.Inventarios.Where(i => i.IdVariante == v.IdVariante).Select(i => (int?)i.Stock).Sum() ?? 0
                             let stockReservado = (from d in _db.DetallesReserva join r in _db.Reservas on d.IdReserva equals r.IdReserva where d.IdVariante == v.IdVariante && (r.Estado == EstadoReserva.PENDIENTE || r.Estado == EstadoReserva.CONFIRMADA) && r.FechaVencimiento > DateTime.UtcNow select (int?)d.Cantidad).Sum() ?? 0
                             select new
                             {
                                 v.IdVariante,
                                 v.Sku,
                                 v.IdTalla,
                                 Talla = t.Codigo,
                                 v.IdColor,
                                 Color = c.Nombre,
                                 ColorHex = c.CodigoHex,
                                 v.Precio,
                                 v.Procedencia,
                                 StockTotal = stockTotal,
                                 StockReservado = stockReservado,
                                 Stock = stockTotal - stockReservado > 0 ? stockTotal - stockReservado : 0
                             })
                    .ToList()
            }).ToListAsync(cancellationToken);

        return Ok(productos);
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetProductById(long id, CancellationToken cancellationToken)
    {
        var producto = await _db.Productos.AsNoTracking()
            .Where(p => p.IdProducto == id && p.Estado == EstadoRegistro.ACTIVO)
            .Select(p => new
            {
                p.IdProducto,
                p.Nombre,
                p.Descripcion,
                p.PublicoObjetivo,
                p.IdCategoria,
                Categoria = _db.Categorias.Where(c => c.IdCategoria == p.IdCategoria).Select(c => c.Nombre).FirstOrDefault(),
                p.IdMarca,
                Marca = _db.Marcas.Where(m => m.IdMarca == p.IdMarca).Select(m => m.Nombre).FirstOrDefault(),
                Imagenes = _db.ImagenesProducto.Where(i => i.IdProducto == p.IdProducto)
                    .OrderByDescending(i => i.EsPrincipal)
                    .Select(i => new { i.UrlImagen, i.TextoAlternativo, i.EsPrincipal }).ToList(),
                Variantes = (from v in _db.VariantesProducto
                             join t in _db.Tallas on v.IdTalla equals t.IdTalla
                             join c in _db.Colores on v.IdColor equals c.IdColor
                             where v.IdProducto == p.IdProducto && v.Estado == EstadoRegistro.ACTIVO
                             let stockTotal = _db.Inventarios.Where(i => i.IdVariante == v.IdVariante).Select(i => (int?)i.Stock).Sum() ?? 0
                             let stockReservado = (from d in _db.DetallesReserva join r in _db.Reservas on d.IdReserva equals r.IdReserva where d.IdVariante == v.IdVariante && (r.Estado == EstadoReserva.PENDIENTE || r.Estado == EstadoReserva.CONFIRMADA) && r.FechaVencimiento > DateTime.UtcNow select (int?)d.Cantidad).Sum() ?? 0
                             select new
                             {
                                 v.IdVariante,
                                 v.Sku,
                                 v.IdTalla,
                                 Talla = t.Codigo,
                                 v.IdColor,
                                 Color = c.Nombre,
                                 ColorHex = c.CodigoHex,
                                 v.Precio,
                                 v.Procedencia,
                                 StockTotal = stockTotal,
                                 StockReservado = stockReservado,
                                 Stock = stockTotal - stockReservado > 0 ? stockTotal - stockReservado : 0
                             })
                    .ToList()
            }).SingleOrDefaultAsync(cancellationToken);

        if (producto == null)
        {
            return NotFound(new { mensaje = "No se encontrÃ³ el producto." });
        }

        return Ok(producto);
    }

    [AllowAnonymous]
    [HttpGet("categorias/{idCategoria:long}")]
    public async Task<IActionResult> GetProductsByCategory(long idCategoria, CancellationToken cancellationToken)
    {
        var categoriaExiste = await _db.Categorias.AnyAsync(x => x.IdCategoria == idCategoria, cancellationToken);
        if (!categoriaExiste)
        {
            return NotFound(new { mensaje = "No se encontrÃ³ la categorÃ­a." });
        }

        return await GetProducts(idCategoria, cancellationToken);
    }

    [AllowAnonymous]
    [HttpGet("/api/catalogo/categorias")]
    public async Task<IActionResult> GetCategorias(CancellationToken cancellationToken)
    {
        var categorias = await _db.Categorias.AsNoTracking()
            .Where(c => c.Estado == EstadoRegistro.ACTIVO)
            .OrderBy(c => c.Nombre)
            .Select(c => new { c.IdCategoria, c.Nombre, c.Descripcion })
            .ToListAsync(cancellationToken);

        return Ok(categorias);
    }

    [AllowAnonymous]
    [HttpGet("/api/catalogo/ciudades")]
    public async Task<IActionResult> GetCiudades(CancellationToken cancellationToken)
    {
        var ciudades = await (from c in _db.Ciudades.AsNoTracking()
                              join d in _db.Departamentos.AsNoTracking() on c.IdDepartamento equals d.IdDepartamento
                              orderby d.Nombre, c.Nombre
                              select new
                              {
                                  c.IdCiudad,
                                  c.Nombre,
                                  c.IdDepartamento,
                                  Departamento = d.Nombre
                              }).ToListAsync(cancellationToken);

        return Ok(ciudades);
    }
}

[ApiController]
[Route("api/clientes/mi-perfil")]
[Authorize]
public class MiPerfilController : ControllerBase
{
    private readonly LeFilDbContext _db;
    public MiPerfilController(LeFilDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        if (idUsuario == null)
        {
            return Unauthorized(new { mensaje = "El token no es vÃ¡lido." });
        }

        var perfil = await (from c in _db.Clientes.AsNoTracking()
                            join u in _db.Usuarios.AsNoTracking() on c.IdUsuario equals u.IdUsuario
                            where c.IdUsuario == idUsuario.Value
                            select new
                            {
                                c.IdCliente,
                                u.Nombres,
                                u.Apellidos,
                                u.Correo,
                                u.Telefono,
                                c.DocumentoIdentidad,
                                c.FechaNacimiento,
                                c.Observaciones
                            }).SingleOrDefaultAsync(cancellationToken);

        if (perfil == null)
        {
            return NotFound(new { mensaje = "No se encontrÃ³ el perfil." });
        }

        return Ok(perfil);
    }

    [HttpPut]
    public async Task<IActionResult> Update(ActualizarPerfilRequest request, CancellationToken cancellationToken)
    {
        var idUsuario = SeguridadService.ObtenerIdUsuario(User);
        if (idUsuario == null)
        {
            return Unauthorized(new { mensaje = "El token no es vÃ¡lido." });
        }

        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == idUsuario.Value, cancellationToken);
        var cliente = await _db.Clientes.SingleOrDefaultAsync(x => x.IdUsuario == idUsuario.Value, cancellationToken);
        if (usuario == null || cliente == null)
        {
            return NotFound(new { mensaje = "No se encontrÃ³ el perfil." });
        }

        usuario.Nombres = request.Nombres.Trim();
        usuario.Apellidos = request.Apellidos.Trim();
        usuario.Telefono = string.IsNullOrWhiteSpace(request.Telefono) ? null : request.Telefono.Trim();
        cliente.DocumentoIdentidad = string.IsNullOrWhiteSpace(request.DocumentoIdentidad) ? null : request.DocumentoIdentidad.Trim();
        cliente.FechaNacimiento = request.FechaNacimiento;
        cliente.Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim();

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar el perfil. Revisa el documento de identidad." });
        }

        return NoContent();
    }
}

