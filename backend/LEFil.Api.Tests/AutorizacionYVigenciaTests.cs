using System.Security.Claims;
using LEFil.Api.Controllers;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LEFil.Api.Tests;

// Pruebas de autorización por rol (ADMINISTRADOR, VENDEDOR, CLIENTE y un rol de solo consulta),
// de escritura genérica en tablas operativas y de control de vencimiento de reservas.
public class AutorizacionYVigenciaTests
{
    private static readonly string[] PermisosSistema =
    [
        "catalogo.ver", "catalogo.editar", "inventario.ver", "inventario.ajustar", "ventas.crear", "ventas.ver",
        "compras.crear", "compras.recibir", "envios.gestionar", "usuarios.gestionar"
    ];

    // Espejo de database/datos_iniciales/01_roles_y_permisos.sql para VENDEDOR y CLIENTE.
    private static readonly string[] PermisosVendedor =
    [
        "catalogo.ver", "catalogo.editar", "inventario.ver", "inventario.ajustar", "ventas.crear", "ventas.ver",
        "compras.crear", "compras.recibir", "envios.gestionar"
    ];

    // Rol de prueba que solo consulta: no debe poder escribir en ninguna tabla.
    private static readonly string[] PermisosConsultor = ["catalogo.ver", "inventario.ver", "ventas.ver"];

    private static LeFilDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<LeFilDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new LeFilDbContext(options);
    }

    private static IConfiguration CrearConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ClaveDePruebasSeguraDeMasDeTreintaYDosCaracteres2026!",
                ["Jwt:Issuer"] = "LEFil.Api.Tests",
                ["Jwt:Audience"] = "LEFil.Frontend.Tests",
                ["Jwt:ExpirationHours"] = "2"
            })
            .Build();

    private static async Task<Dictionary<string, Rol>> SembrarRolesAsync(LeFilDbContext db)
    {
        var roles = new Dictionary<string, Rol>
        {
            ["ADMINISTRADOR"] = new() { Nombre = "ADMINISTRADOR", Estado = EstadoRegistro.ACTIVO },
            ["VENDEDOR"] = new() { Nombre = "VENDEDOR", Estado = EstadoRegistro.ACTIVO },
            ["CLIENTE"] = new() { Nombre = "CLIENTE", Estado = EstadoRegistro.ACTIVO },
            ["CONSULTOR"] = new() { Nombre = "CONSULTOR", Estado = EstadoRegistro.ACTIVO },
        };
        db.Roles.AddRange(roles.Values);
        var permisos = PermisosSistema.ToDictionary(
            c => c,
            c => new Permiso { Codigo = c, Modulo = c.Split('.')[0].ToUpperInvariant(), Nombre = c, Estado = EstadoRegistro.ACTIVO });
        db.Permisos.AddRange(permisos.Values);
        await db.SaveChangesAsync();

        void Asignar(string rol, IEnumerable<string> codigos)
        {
            foreach (var codigo in codigos)
            {
                db.RolesPermisos.Add(new RolPermiso { IdRol = roles[rol].IdRol, IdPermiso = permisos[codigo].IdPermiso });
            }
        }

        Asignar("VENDEDOR", PermisosVendedor);
        Asignar("CLIENTE", ["catalogo.ver"]);
        Asignar("CONSULTOR", PermisosConsultor);
        await db.SaveChangesAsync();
        return roles;
    }

    private static async Task<Usuario> CrearUsuarioAsync(LeFilDbContext db, Rol rol, string correo)
    {
        var usuario = new Usuario { IdRol = rol.IdRol, Nombres = rol.Nombre, Apellidos = "Prueba", Correo = correo, PasswordHash = "x", Estado = EstadoRegistro.ACTIVO };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return usuario;
    }

    // Contexto de controlador con identidad y servicios de seguridad, igual que en la aplicación.
    private static ControllerContext CrearContextoAutorizado(LeFilDbContext db, Usuario usuario, string rol)
    {
        var services = new ServiceCollection();
        services.AddSingleton(new SeguridadService(db, CrearConfig()));
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Role, rol),
            new("jti", Guid.NewGuid().ToString())
        };
        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                RequestServices = services.BuildServiceProvider(),
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"))
            }
        };
    }

    // Ejecuta el filtro real RequierePermiso con la identidad indicada.
    private static async Task<IActionResult?> EvaluarFiltroAsync(LeFilDbContext db, Usuario usuario, string permiso)
    {
        var services = new ServiceCollection();
        services.AddSingleton(new SeguridadService(db, CrearConfig()));
        var httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider(),
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()), new Claim("jti", Guid.NewGuid().ToString())], "Bearer"))
        };
        var filterContext = new AuthorizationFilterContext(new ActionContext(httpContext, new RouteData(), new ActionDescriptor()), []);
        await new RequierePermisoAttribute(permiso).OnAuthorizationAsync(filterContext);
        return filterContext.Result;
    }

    // Catálogo mínimo con una variante, stock físico y una ubicación activa.
    private static async Task<(Cliente Cliente, Usuario UsuarioCliente, VarianteProducto Variante, Ubicacion Ubicacion)> SembrarCatalogoAsync(LeFilDbContext db, int stock)
    {
        var roles = await SembrarRolesAsync(db);
        var usuarioCliente = await CrearUsuarioAsync(db, roles["CLIENTE"], "cliente.vigencia@example.com");
        var cliente = new Cliente { IdUsuario = usuarioCliente.IdUsuario };
        db.Clientes.Add(cliente);

        var categoria = new Categoria { Nombre = "Conjuntos", Estado = EstadoRegistro.ACTIVO };
        var marca = new Marca { Nombre = "LE-FIL", Estado = EstadoRegistro.ACTIVO };
        var talla = new Talla { Codigo = "M", Descripcion = "Mediana" };
        var color = new Color { Nombre = "Oliva", CodigoHex = "#78866B" };
        var ubicacion = new Ubicacion { IdCiudad = 1, Nombre = "Tienda Principal", Tipo = TipoUbicacion.TIENDA, Estado = EstadoRegistro.ACTIVO };
        db.AddRange(categoria, marca, talla, color, ubicacion);
        await db.SaveChangesAsync();

        var producto = new Producto { IdCategoria = categoria.IdCategoria, IdMarca = marca.IdMarca, Nombre = "Conjunto Olivo", PublicoObjetivo = PublicoObjetivo.UNISEX, Estado = EstadoRegistro.ACTIVO };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        var variante = new VarianteProducto { IdProducto = producto.IdProducto, IdTalla = talla.IdTalla, IdColor = color.IdColor, Sku = "OLV-M-02", Precio = 250m, Costo = 120m, Procedencia = Procedencia.BOLIVIA, Estado = EstadoRegistro.ACTIVO };
        db.VariantesProducto.Add(variante);
        await db.SaveChangesAsync();

        db.Inventarios.Add(new Inventario { IdVariante = variante.IdVariante, IdUbicacion = ubicacion.IdUbicacion, Stock = stock, StockMinimo = 1, FechaActualizacion = DateTime.UtcNow });
        await db.SaveChangesAsync();
        return (cliente, usuarioCliente, variante, ubicacion);
    }

    // Reserva activa creada directamente en la base, con vencimiento arbitrario (para simular el paso del tiempo).
    private static async Task<Reserva> SembrarReservaAsync(LeFilDbContext db, Cliente cliente, VarianteProducto variante, int cantidad, EstadoReserva estado, DateTime vencimientoUtc)
    {
        var reserva = new Reserva
        {
            IdCliente = cliente.IdCliente,
            FechaReserva = vencimientoUtc.AddDays(-3),
            FechaVencimiento = vencimientoUtc,
            Estado = estado
        };
        db.Reservas.Add(reserva);
        await db.SaveChangesAsync();
        db.DetallesReserva.Add(new DetalleReserva { IdReserva = reserva.IdReserva, IdVariante = variante.IdVariante, Cantidad = cantidad, PrecioUnitario = variante.Precio });
        await db.SaveChangesAsync();
        return reserva;
    }

    // ---------- Punto 1: escritura genérica y permisos de lectura ----------

    [Fact]
    public async Task CrudGenerico_UsuarioConSoloLectura_NoPuedeCrearEnTablaOperativa()
    {
        using var db = CrearContexto();
        var roles = await SembrarRolesAsync(db);
        var consultor = await CrearUsuarioAsync(db, roles["CONSULTOR"], "consultor@example.com");
        var controller = new ReservasController(db) { ControllerContext = CrearContextoAutorizado(db, consultor, "CONSULTOR") };

        var res = await controller.Create(new Reserva { IdCliente = 1, FechaReserva = DateTime.UtcNow, FechaVencimiento = DateTime.UtcNow.AddDays(3), Estado = EstadoReserva.CONFIRMADA }, CancellationToken.None);

        var objeto = Assert.IsType<ObjectResult>(res);
        Assert.Equal(StatusCodes.Status405MethodNotAllowed, objeto.StatusCode);
        Assert.Empty(await db.Reservas.ToListAsync());
    }

    [Fact]
    public async Task CrudGenerico_VendedorTampocoPuedeEscribirTablasOperativas()
    {
        using var db = CrearContexto();
        var roles = await SembrarRolesAsync(db);
        var vendedor = await CrearUsuarioAsync(db, roles["VENDEDOR"], "vendedor@example.com");
        var controller = new InventariosAdminController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };

        // Un vendedor tiene inventario.ajustar, pero el stock solo cambia en /api/inventarios/ajustes.
        var res = await controller.Create(new Inventario { IdVariante = 1, IdUbicacion = 1, Stock = 999, FechaActualizacion = DateTime.UtcNow }, CancellationToken.None);

        Assert.Equal(StatusCodes.Status405MethodNotAllowed, Assert.IsType<ObjectResult>(res).StatusCode);
        Assert.Empty(await db.Inventarios.ToListAsync());
    }

    [Fact]
    public async Task CrudGenerico_BorrarYEditarTablaOperativaSeBloquea()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, _) = await SembrarCatalogoAsync(db, stock: 5);
        var reserva = await SembrarReservaAsync(db, cliente, variante, 1, EstadoReserva.PENDIENTE, DateTime.UtcNow.AddDays(2));
        var admin = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "ADMINISTRADOR"), "admin.op@example.com");
        var controller = new PagosController(db) { ControllerContext = CrearContextoAutorizado(db, admin, "ADMINISTRADOR") };

        var pago = new Pago { IdVenta = 1, Monto = 1, Metodo = MetodoPago.EFECTIVO, Estado = EstadoPago.CONFIRMADO, FechaPago = DateTime.UtcNow };
        db.Pagos.Add(pago);
        await db.SaveChangesAsync();

        var upd = await controller.Update(pago.IdPago, new Pago { IdVenta = 1, Monto = 999, Metodo = MetodoPago.QR, Estado = EstadoPago.RECHAZADO, FechaPago = DateTime.UtcNow }, CancellationToken.None);
        var del = await controller.Delete(pago.IdPago, CancellationToken.None);

        Assert.Equal(StatusCodes.Status405MethodNotAllowed, Assert.IsType<ObjectResult>(upd).StatusCode);
        Assert.Equal(StatusCodes.Status405MethodNotAllowed, Assert.IsType<ObjectResult>(del).StatusCode);
        Assert.Equal(1m, (await db.Pagos.SingleAsync()).Monto);
        Assert.Equal(EstadoReserva.PENDIENTE, reserva.Estado);
    }

    [Fact]
    public async Task CrudGenerico_EscrituraRequiereSuPermisoPropio()
    {
        using var db = CrearContexto();
        var roles = await SembrarRolesAsync(db);
        var vendedor = await CrearUsuarioAsync(db, roles["VENDEDOR"], "vendedor.marcas@example.com");
        var consultor = await CrearUsuarioAsync(db, roles["CONSULTOR"], "consultor.marcas@example.com");

        var sinPermiso = new MarcasController(db) { ControllerContext = CrearContextoAutorizado(db, consultor, "CONSULTOR") };
        var conPermiso = new MarcasController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };

        var denegado = await sinPermiso.Create(new Marca { Nombre = "Intrusa", Estado = EstadoRegistro.ACTIVO }, CancellationToken.None);
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(denegado).StatusCode);
        Assert.Empty(await db.Marcas.ToListAsync());

        var permitido = await conPermiso.Create(new Marca { Nombre = "Nueva", Estado = EstadoRegistro.ACTIVO }, CancellationToken.None);
        Assert.IsType<CreatedAtActionResult>(permitido);
        Assert.Single(await db.Marcas.ToListAsync());
    }

    [Fact]
    public async Task CrudGenerico_LecturaSinPermisoEsRechazadaPorElFiltro()
    {
        using var db = CrearContexto();
        var roles = await SembrarRolesAsync(db);
        var cliente = await CrearUsuarioAsync(db, roles["CLIENTE"], "cliente.filtro@example.com");
        var vendedor = await CrearUsuarioAsync(db, roles["VENDEDOR"], "vendedor.filtro@example.com");

        // El cliente nunca es personal: el filtro lo rechaza aunque el permiso exista.
        var resultadoCliente = await EvaluarFiltroAsync(db, cliente, "ventas.ver");
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(resultadoCliente).StatusCode);

        // El vendedor no tiene usuarios.gestionar.
        var resultadoVendedor = await EvaluarFiltroAsync(db, vendedor, "usuarios.gestionar");
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(resultadoVendedor).StatusCode);

        // El vendedor sí puede consultar ventas.
        Assert.Null(await EvaluarFiltroAsync(db, vendedor, "ventas.ver"));
    }

    [Fact]
    public async Task OperacionesDeVenta_SoloPermitidasAPersonalConPermisoCrear()
    {
        using var db = CrearContexto();
        var roles = await SembrarRolesAsync(db);
        var cliente = await CrearUsuarioAsync(db, roles["CLIENTE"], "cliente.venta@example.com");
        var consultor = await CrearUsuarioAsync(db, roles["CONSULTOR"], "consultor.venta@example.com");
        var vendedor = await CrearUsuarioAsync(db, roles["VENDEDOR"], "vendedor.venta.filtro@example.com");

        var clienteBloqueado = await EvaluarFiltroAsync(db, cliente, "ventas.crear");
        var consultorBloqueado = await EvaluarFiltroAsync(db, consultor, "ventas.crear");
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(clienteBloqueado).StatusCode);
        Assert.Equal(StatusCodes.Status403Forbidden, Assert.IsType<ObjectResult>(consultorBloqueado).StatusCode);
        Assert.Null(await EvaluarFiltroAsync(db, vendedor, "ventas.crear"));
    }

    [Fact]
    public async Task RolAdministrador_PuedeEscribirCatalogoYUsuariosSegunSuPermiso()
    {
        using var db = CrearContexto();
        var roles = await SembrarRolesAsync(db);
        var admin = await CrearUsuarioAsync(db, roles["ADMINISTRADOR"], "admin.rol@example.com");

        Assert.Null(await EvaluarFiltroAsync(db, admin, "usuarios.gestionar"));

        var controller = new TallasController(db) { ControllerContext = CrearContextoAutorizado(db, admin, "ADMINISTRADOR") };
        var res = await controller.Create(new Talla { Codigo = "XL", Descripcion = "Extra grande" }, CancellationToken.None);
        Assert.IsType<CreatedAtActionResult>(res);
    }

    // ---------- Punto 2: vencimiento de reservas ----------

    [Fact]
    public async Task ReservaVencida_LiberaStockParaNuevaReserva()
    {
        using var db = CrearContexto();
        var (cliente, usuarioCliente, variante, _) = await SembrarCatalogoAsync(db, stock: 2);
        // Reserva de 2 unidades cuyo plazo ya venció pero que aún figura como PENDIENTE.
        var vencida = await SembrarReservaAsync(db, cliente, variante, 2, EstadoReserva.PENDIENTE, DateTime.UtcNow.AddMinutes(-5));

        var controller = new MisReservasController(db) { ControllerContext = CrearContextoAutorizado(db, usuarioCliente, "CLIENTE") };
        var nueva = await controller.Create(new CrearMiReservaRequest { Detalles = [new ReservaDetalleRequest(variante.IdVariante, 2)] }, CancellationToken.None);

        Assert.IsType<CreatedAtActionResult>(nueva);
        await db.Entry(vencida).ReloadAsync();
        Assert.Equal(EstadoReserva.VENCIDA, vencida.Estado);
    }

    [Fact]
    public async Task ReservaVencida_NoCuentaComoStockComprometidoAunSinBarrido()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, _) = await SembrarCatalogoAsync(db, stock: 2);
        await SembrarReservaAsync(db, cliente, variante, 2, EstadoReserva.CONFIRMADA, DateTime.UtcNow.AddMinutes(-1));

        var comprometido = await ReservaVigencia.DetallesComprometidos(db, DateTime.UtcNow)
            .Where(d => d.IdVariante == variante.IdVariante)
            .SumAsync(d => (int?)d.Cantidad) ?? 0;

        Assert.Equal(0, comprometido);
    }

    [Fact]
    public async Task ReservaVencida_NoBloqueaUnAjusteDeSalida()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, ubicacion) = await SembrarCatalogoAsync(db, stock: 2);
        var vencida = await SembrarReservaAsync(db, cliente, variante, 2, EstadoReserva.PENDIENTE, DateTime.UtcNow.AddMinutes(-5));
        var admin = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "ADMINISTRADOR"), "admin.ajuste@example.com");

        var controller = new AjustesInventarioController(db) { ControllerContext = CrearContextoAutorizado(db, admin, "ADMINISTRADOR") };
        var res = await controller.Ajustar(new AjusteInventarioRequest(variante.IdVariante, ubicacion.IdUbicacion, TipoMovimiento.SALIDA, 2, "Merma"), CancellationToken.None);

        Assert.IsType<OkObjectResult>(res);
        Assert.Equal(0, (await db.Inventarios.SingleAsync()).Stock);
        Assert.Equal(EstadoReserva.VENCIDA, (await db.Reservas.SingleAsync(r => r.IdReserva == vencida.IdReserva)).Estado);
    }

    [Fact]
    public async Task VentaDesdeReservaVencida_EsRechazada()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, ubicacion) = await SembrarCatalogoAsync(db, stock: 2);
        var vencida = await SembrarReservaAsync(db, cliente, variante, 2, EstadoReserva.CONFIRMADA, DateTime.UtcNow.AddMinutes(-5));
        var vendedor = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "VENDEDOR"), "vendedor.venta@example.com");

        var controller = new VentasController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };
        var res = await controller.Create(new CrearVentaRequest(cliente.IdCliente, ubicacion.IdUbicacion, MetodoPago.EFECTIVO,
            [new VentaDetalleRequest(variante.IdVariante, 2)], null, null, vencida.IdReserva), CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(res);
        Assert.Empty(await db.Ventas.ToListAsync());
        Assert.Equal(2, (await db.Inventarios.SingleAsync()).Stock);
    }

    [Fact]
    public async Task ReservaVencida_NoSePuedeReactivarDesdeAdministracion()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, _) = await SembrarCatalogoAsync(db, stock: 5);
        var vencida = await SembrarReservaAsync(db, cliente, variante, 1, EstadoReserva.PENDIENTE, DateTime.UtcNow.AddMinutes(-5));
        var vendedor = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "VENDEDOR"), "vendedor.reactiva@example.com");
        var controller = new ReservasOperacionesController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };

        var res = await controller.Actualizar(vencida.IdReserva, new ReservaRequest(cliente.IdCliente, DateTimeOffset.UtcNow.AddDays(-3), DateTimeOffset.UtcNow.AddDays(2),
            EstadoReserva.CONFIRMADA, [new ReservaDetalleRequest(variante.IdVariante, 1)], null), CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(res);
        Assert.Equal(EstadoReserva.VENCIDA, (await db.Reservas.SingleAsync()).Estado);
    }

    [Fact]
    public async Task ReservaConvertida_NoSePuedeModificarDesdeAdministracion()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, _) = await SembrarCatalogoAsync(db, stock: 5);
        var convertida = await SembrarReservaAsync(db, cliente, variante, 1, EstadoReserva.CONVERTIDA_VENTA, DateTime.UtcNow.AddDays(2));
        var vendedor = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "VENDEDOR"), "vendedor.convertida@example.com");
        var controller = new ReservasOperacionesController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };

        var res = await controller.Actualizar(convertida.IdReserva, new ReservaRequest(cliente.IdCliente, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(2),
            EstadoReserva.PENDIENTE, [new ReservaDetalleRequest(variante.IdVariante, 1)], null), CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(res);
    }

    [Fact]
    public async Task ReservaActivaConVencimientoPasado_NoSeCrea()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, _) = await SembrarCatalogoAsync(db, stock: 5);
        var vendedor = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "VENDEDOR"), "vendedor.pasado@example.com");
        var controller = new ReservasOperacionesController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };

        var res = await controller.Crear(new ReservaRequest(cliente.IdCliente, DateTimeOffset.UtcNow.AddDays(-5), DateTimeOffset.UtcNow.AddDays(-1),
            EstadoReserva.PENDIENTE, [new ReservaDetalleRequest(variante.IdVariante, 1)], null), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(res);
        Assert.Empty(await db.Reservas.ToListAsync());
    }

    [Fact]
    public async Task EndpointVencer_MarcaSoloLasReservasVencidas()
    {
        using var db = CrearContexto();
        var (cliente, _, variante, _) = await SembrarCatalogoAsync(db, stock: 10);
        var vencida = await SembrarReservaAsync(db, cliente, variante, 1, EstadoReserva.PENDIENTE, DateTime.UtcNow.AddMinutes(-5));
        var vigente = await SembrarReservaAsync(db, cliente, variante, 1, EstadoReserva.CONFIRMADA, DateTime.UtcNow.AddDays(1));
        var cancelada = await SembrarReservaAsync(db, cliente, variante, 1, EstadoReserva.CANCELADA, DateTime.UtcNow.AddMinutes(-5));
        var vendedor = await CrearUsuarioAsync(db, await db.Roles.SingleAsync(r => r.Nombre == "VENDEDOR"), "vendedor.barrido@example.com");
        var controller = new ReservasOperacionesController(db) { ControllerContext = CrearContextoAutorizado(db, vendedor, "VENDEDOR") };

        var res = Assert.IsType<OkObjectResult>(await controller.MarcarVencidas(CancellationToken.None));

        Assert.Equal(1, await ContarVencidasAsync(res));
        Assert.Equal(EstadoReserva.VENCIDA, (await db.Reservas.SingleAsync(r => r.IdReserva == vencida.IdReserva)).Estado);
        Assert.Equal(EstadoReserva.CONFIRMADA, (await db.Reservas.SingleAsync(r => r.IdReserva == vigente.IdReserva)).Estado);
        Assert.Equal(EstadoReserva.CANCELADA, (await db.Reservas.SingleAsync(r => r.IdReserva == cancelada.IdReserva)).Estado);

        // Es idempotente: una segunda ejecución no cambia nada.
        var segunda = Assert.IsType<OkObjectResult>(await controller.MarcarVencidas(CancellationToken.None));
        Assert.Equal(0, await ContarVencidasAsync(segunda));
    }

    private static Task<int> ContarVencidasAsync(OkObjectResult resultado)
    {
        var propiedad = resultado.Value!.GetType().GetProperty("reservasVencidas")!;
        return Task.FromResult((int)propiedad.GetValue(resultado.Value)!);
    }
}
