using System.Security.Claims;
using LEFil.Api.Controllers;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LEFil.Api.Tests;

public class AuthAndReservasClienteTests
{
    private static LeFilDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<LeFilDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new LeFilDbContext(options);
    }

    private static IConfiguration CrearConfigJwt() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ClaveDePruebasSeguraDeMasDeTreintaYDosCaracteres2026!",
                ["Jwt:Issuer"] = "LEFil.Api.Tests",
                ["Jwt:Audience"] = "LEFil.Frontend.Tests",
                ["Jwt:ExpirationHours"] = "2"
            })
            .Build();

    private static async Task<(Rol RolAdmin, Rol RolCliente, Permiso PermisoVentasCrear)> SembrarSeguridadAsync(LeFilDbContext db)
    {
        var rolAdmin = new Rol { Nombre = "ADMINISTRADOR", Estado = EstadoRegistro.ACTIVO };
        var rolCliente = new Rol { Nombre = "CLIENTE", Estado = EstadoRegistro.ACTIVO };
        var permCatalogo = new Permiso { Codigo = "catalogo.ver", Modulo = "CATALOGO", Nombre = "Ver catálogo", Estado = EstadoRegistro.ACTIVO };
        var permVentasCrear = new Permiso { Codigo = "ventas.crear", Modulo = "VENTAS", Nombre = "Crear ventas", Estado = EstadoRegistro.ACTIVO };
        db.Roles.AddRange(rolAdmin, rolCliente);
        db.Permisos.AddRange(permCatalogo, permVentasCrear);
        await db.SaveChangesAsync();

        db.RolesPermisos.Add(new RolPermiso { IdRol = rolAdmin.IdRol, IdPermiso = permVentasCrear.IdPermiso });
        db.RolesPermisos.Add(new RolPermiso { IdRol = rolCliente.IdRol, IdPermiso = permCatalogo.IdPermiso });
        // Incluso si una BD antigua hubiese otorgado ventas.crear al rol CLIENTE, el filtro debe bloquearlo.
        await db.SaveChangesAsync();

        return (rolAdmin, rolCliente, permVentasCrear);
    }

    private static async Task<(Cliente Cliente1, Cliente Cliente2, VarianteProducto Variante, Ubicacion Ubicacion)> SembrarEscenarioReservasAsync(LeFilDbContext db, int stock)
    {
        var (_, rolCliente, _) = await SembrarSeguridadAsync(db);
        var u1 = new Usuario { IdRol = rolCliente.IdRol, Nombres = "Ana", Apellidos = "Uno", Correo = "ana@example.com", PasswordHash = "x", Estado = EstadoRegistro.ACTIVO };
        var u2 = new Usuario { IdRol = rolCliente.IdRol, Nombres = "Luis", Apellidos = "Dos", Correo = "luis@example.com", PasswordHash = "x", Estado = EstadoRegistro.ACTIVO };
        db.Usuarios.AddRange(u1, u2);
        await db.SaveChangesAsync();

        var c1 = new Cliente { IdUsuario = u1.IdUsuario };
        var c2 = new Cliente { IdUsuario = u2.IdUsuario };
        db.Clientes.AddRange(c1, c2);

        var cat = new Categoria { Nombre = "Conjuntos", Estado = EstadoRegistro.ACTIVO };
        var marca = new Marca { Nombre = "LE-FIL", Estado = EstadoRegistro.ACTIVO };
        var talla = new Talla { Codigo = "M", Descripcion = "Mediana" };
        var color = new Color { Nombre = "Oliva", CodigoHex = "#78866B" };
        var ubicacion = new Ubicacion { IdCiudad = 1, Nombre = "Tienda Principal", Tipo = TipoUbicacion.TIENDA, Estado = EstadoRegistro.ACTIVO };
        db.Categorias.Add(cat);
        db.Marcas.Add(marca);
        db.Tallas.Add(talla);
        db.Colores.Add(color);
        db.Ubicaciones.Add(ubicacion);
        await db.SaveChangesAsync();

        var producto = new Producto { IdCategoria = cat.IdCategoria, IdMarca = marca.IdMarca, Nombre = "Conjunto Olivo", PublicoObjetivo = PublicoObjetivo.UNISEX, Estado = EstadoRegistro.ACTIVO };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        var variante = new VarianteProducto { IdProducto = producto.IdProducto, IdTalla = talla.IdTalla, IdColor = color.IdColor, Sku = "OLV-M-01", Precio = 250m, Costo = 120m, Procedencia = Procedencia.BOLIVIA, Estado = EstadoRegistro.ACTIVO };
        db.VariantesProducto.Add(variante);
        await db.SaveChangesAsync();

        db.Inventarios.Add(new Inventario { IdVariante = variante.IdVariante, IdUbicacion = ubicacion.IdUbicacion, Stock = stock, StockMinimo = 1, FechaActualizacion = DateTime.UtcNow });
        await db.SaveChangesAsync();

        return (c1, c2, variante, ubicacion);
    }

    private static ControllerContext CrearContextoUsuario(long idUsuario, string rol, string? jti = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, idUsuario.ToString()),
            new(ClaimTypes.Role, rol),
            new("jti", jti ?? Guid.NewGuid().ToString())
        };
        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"))
            }
        };
    }

    [Fact]
    public async Task Registro_CreaClienteConRolClienteYRechazaCorreoDuplicado()
    {
        using var db = CrearContexto();
        await SembrarSeguridadAsync(db);
        var hasher = new PasswordHasher<Usuario>();
        var seg = new SeguridadService(db, CrearConfigJwt());
        var controller = new AuthController(db, hasher, seg);

        var ok = await controller.Register(new RegistroRequest
        {
            Nombres = "María",
            Apellidos = "López",
            Correo = "maria.prueba@example.com",
            Contrasena = "Password2026"
        }, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(ok);
        var auth = Assert.IsType<AuthResponse>(okResult.Value);
        Assert.Equal("CLIENTE", auth.Rol);
        Assert.False(string.IsNullOrWhiteSpace(auth.Token));
        Assert.Equal(1, await db.Clientes.CountAsync());

        var dup = await controller.Register(new RegistroRequest
        {
            Nombres = "Otra",
            Apellidos = "Persona",
            Correo = "MARIA.PRUEBA@example.com",
            Contrasena = "Password2026"
        }, CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(dup);
    }

    [Fact]
    public async Task Registro_RechazaRolClienteInactivo()
    {
        using var db = CrearContexto();
        var (_, rolCliente, _) = await SembrarSeguridadAsync(db);
        rolCliente.Estado = EstadoRegistro.INACTIVO;
        await db.SaveChangesAsync();
        var controller = new AuthController(db, new PasswordHasher<Usuario>(), new SeguridadService(db, CrearConfigJwt()));
        var res = await controller.Register(new RegistroRequest
        {
            Nombres = "Ana",
            Apellidos = "Prueba",
            Correo = "inactiva@example.com",
            Contrasena = "Clave2026"
        }, CancellationToken.None);
        Assert.Equal(503, Assert.IsType<ObjectResult>(res).StatusCode);
        Assert.Empty(await db.Usuarios.ToListAsync());
        Assert.Empty(await db.Clientes.ToListAsync());
    }

    [Fact]
    public async Task Registro_RechazaContrasenaInsegura()
    {
        using var db = CrearContexto();
        await SembrarSeguridadAsync(db);
        var controller = new AuthController(db, new PasswordHasher<Usuario>(), new SeguridadService(db, CrearConfigJwt()));

        var res = await controller.Register(new RegistroRequest
        {
            Nombres = "Ana",
            Apellidos = "Test",
            Correo = "ana.debil@example.com",
            Contrasena = "sololetras"
        }, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(res);
    }

    [Fact]
    public async Task Login_RechazaCredencialesIncorrectasYUsuarioInactivo()
    {
        using var db = CrearContexto();
        var (_, rolCliente, _) = await SembrarSeguridadAsync(db);
        var hasher = new PasswordHasher<Usuario>();
        var activo = new Usuario { IdRol = rolCliente.IdRol, Nombres = "Activo", Apellidos = "Uno", Correo = "activo@example.com", Estado = EstadoRegistro.ACTIVO };
        activo.PasswordHash = hasher.HashPassword(activo, "Clave2026");
        var inactivo = new Usuario { IdRol = rolCliente.IdRol, Nombres = "Inactivo", Apellidos = "Dos", Correo = "inactivo@example.com", Estado = EstadoRegistro.INACTIVO };
        inactivo.PasswordHash = hasher.HashPassword(inactivo, "Clave2026");
        db.Usuarios.AddRange(activo, inactivo);
        await db.SaveChangesAsync();

        var controller = new AuthController(db, hasher, new SeguridadService(db, CrearConfigJwt()));

        Assert.IsType<UnauthorizedObjectResult>(await controller.Login(new LoginRequest { Correo = "activo@example.com", Contrasena = "MalaPassword1" }, CancellationToken.None));
        Assert.IsType<UnauthorizedObjectResult>(await controller.Login(new LoginRequest { Correo = "inactivo@example.com", Contrasena = "Clave2026" }, CancellationToken.None));
        Assert.IsType<OkObjectResult>(await controller.Login(new LoginRequest { Correo = "activo@example.com", Contrasena = "Clave2026" }, CancellationToken.None));
    }

    [Fact]
    public async Task MisReservas_CreaConPrecioDeServidorYPermiteCancelar()
    {
        using var db = CrearContexto();
        var (cliente1, _, variante, _) = await SembrarEscenarioReservasAsync(db, stock: 3);

        var controller = new MisReservasController(db)
        {
            ControllerContext = CrearContextoUsuario(cliente1.IdUsuario, "CLIENTE")
        };

        var creadaRes = await controller.Create(new CrearMiReservaRequest
        {
            Observaciones = "Recojo en tienda",
            Detalles = [new ReservaDetalleRequest(variante.IdVariante, 2)]
        }, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(creadaRes);
        var resumen = Assert.IsType<MisReservasResumenDto>(created.Value);
        Assert.Equal(EstadoReserva.PENDIENTE, resumen.Estado);
        Assert.Equal(500m, resumen.Total);
        Assert.Equal(2, resumen.TotalUnidades);

        var cancelRes = await controller.Cancel(resumen.IdReserva, CancellationToken.None);
        Assert.IsType<OkObjectResult>(cancelRes);
        Assert.Equal(EstadoReserva.CANCELADA, (await db.Reservas.SingleAsync()).Estado);
    }

    [Fact]
    public async Task MisReservas_ImpideConsultarOCancelarReservaAjena()
    {
        using var db = CrearContexto();
        var (cliente1, cliente2, variante, _) = await SembrarEscenarioReservasAsync(db, stock: 5);

        var controller1 = new MisReservasController(db) { ControllerContext = CrearContextoUsuario(cliente1.IdUsuario, "CLIENTE") };
        var created = Assert.IsType<CreatedAtActionResult>(await controller1.Create(new CrearMiReservaRequest
        {
            Detalles = [new ReservaDetalleRequest(variante.IdVariante, 1)]
        }, CancellationToken.None));
        var reservaId = ((MisReservasResumenDto)created.Value!).IdReserva;

        var controller2 = new MisReservasController(db) { ControllerContext = CrearContextoUsuario(cliente2.IdUsuario, "CLIENTE") };
        Assert.IsType<NotFoundObjectResult>(await controller2.GetById(reservaId, CancellationToken.None));
        Assert.IsType<NotFoundObjectResult>(await controller2.Cancel(reservaId, CancellationToken.None));
        var lista2 = Assert.IsType<OkObjectResult>(await controller2.GetMine(CancellationToken.None));
        Assert.Empty((IEnumerable<MisReservasResumenDto>)lista2.Value!);
    }

    [Fact]
    public async Task MisReservas_RechazaStockInsuficienteYVariantesDuplicadas()
    {
        using var db = CrearContexto();
        var (cliente1, _, variante, _) = await SembrarEscenarioReservasAsync(db, stock: 1);
        var controller = new MisReservasController(db) { ControllerContext = CrearContextoUsuario(cliente1.IdUsuario, "CLIENTE") };

        var dup = await controller.Create(new CrearMiReservaRequest
        {
            Detalles = [new ReservaDetalleRequest(variante.IdVariante, 1), new ReservaDetalleRequest(variante.IdVariante, 1)]
        }, CancellationToken.None);
        Assert.IsType<BadRequestObjectResult>(dup);

        var sinStock = await controller.Create(new CrearMiReservaRequest
        {
            Detalles = [new ReservaDetalleRequest(variante.IdVariante, 2)]
        }, CancellationToken.None);
        Assert.IsType<ConflictObjectResult>(sinStock);
    }

    [Fact]
    public async Task RequierePermiso_RechazaClienteAunqueTengaPermisoEnTabla()
    {
        using var db = CrearContexto();
        var (_, rolCliente, permVentasCrear) = await SembrarSeguridadAsync(db);
        db.RolesPermisos.Add(new RolPermiso { IdRol = rolCliente.IdRol, IdPermiso = permVentasCrear.IdPermiso });
        var usuarioCliente = new Usuario { IdRol = rolCliente.IdRol, Nombres = "Cliente", Apellidos = "Uno", Correo = "cli@example.com", PasswordHash = "x", Estado = EstadoRegistro.ACTIVO };
        db.Usuarios.Add(usuarioCliente);
        await db.SaveChangesAsync();

        var services = new ServiceCollection();
        services.AddSingleton(new SeguridadService(db, CrearConfigJwt()));
        var httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, usuarioCliente.IdUsuario.ToString()), new Claim("jti", "jti-1")], "Bearer"))
        };
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        var filterContext = new AuthorizationFilterContext(actionContext, []);

        var filtro = new RequierePermisoAttribute("ventas.crear");
        await filtro.OnAuthorizationAsync(filterContext);

        var result = Assert.IsType<ObjectResult>(filterContext.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
    }

    [Fact]
    public async Task AjusteInventario_RechazaSalidaNegativaOReducirPorDebajoDeReservas()
    {
        using var db = CrearContexto();
        var (cliente1, _, variante, ubicacion) = await SembrarEscenarioReservasAsync(db, stock: 3);

        var resController = new MisReservasController(db) { ControllerContext = CrearContextoUsuario(cliente1.IdUsuario, "CLIENTE") };
        await resController.Create(new CrearMiReservaRequest
        {
            Detalles = [new ReservaDetalleRequest(variante.IdVariante, 2)]
        }, CancellationToken.None);

        var ajusteController = new AjustesInventarioController(db)
        {
            ControllerContext = CrearContextoUsuario(cliente1.IdUsuario, "ADMINISTRADOR")
        };

        var negativa = await ajusteController.Ajustar(new AjusteInventarioRequest(variante.IdVariante, ubicacion.IdUbicacion, TipoMovimiento.SALIDA, 5, "Salida excesiva"), CancellationToken.None);
        Assert.IsType<ConflictObjectResult>(negativa);

        var bajoReservado = await ajusteController.Ajustar(new AjusteInventarioRequest(variante.IdVariante, ubicacion.IdUbicacion, TipoMovimiento.SALIDA, 2, "Pisa reserva"), CancellationToken.None);
        Assert.IsType<ConflictObjectResult>(bajoReservado);

        var valido = await ajusteController.Ajustar(new AjusteInventarioRequest(variante.IdVariante, ubicacion.IdUbicacion, TipoMovimiento.SALIDA, 1, "Salida permitida"), CancellationToken.None);
        Assert.IsType<OkObjectResult>(valido);
        Assert.Equal(2, (await db.Inventarios.SingleAsync()).Stock);
    }
}
