using LEFil.Api.Data;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LEFil.Api.Controllers;

// Rutas de administración para tablas sencillas.
// RequierePermiso valida el permiso de LECTURA a nivel de clase. Las escrituras (POST, PUT, DELETE)
// exigen el permiso indicado en PermisoEscritura. Las tablas operativas (reservas, ventas, pagos,
// inventario, compras) no declaran escritura genérica: sus cambios se hacen en los controladores
// operativos (ventas, reservas, pagos, ajustes de inventario, compras) que validan stock y transacciones.
[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/departamentos")]
public sealed class DepartamentosController(LeFilDbContext db) : CrudController<Departamento>(db)
{
    protected override string? PermisoEscritura => "usuarios.gestionar";
}

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/ciudades")]
public sealed class CiudadesController(LeFilDbContext db) : CrudController<Ciudad>(db)
{
    protected override string? PermisoEscritura => "usuarios.gestionar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/ubicaciones")]
public sealed class UbicacionesController(LeFilDbContext db) : CrudController<Ubicacion>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/roles")]
public sealed class RolesController(LeFilDbContext db) : CrudController<Rol>(db)
{
    protected override string? PermisoEscritura => "usuarios.gestionar";
}

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/permisos")]
public sealed class PermisosController(LeFilDbContext db) : CrudController<Permiso>(db)
{
    protected override string? PermisoEscritura => "usuarios.gestionar";
}

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/roles-permisos")]
public sealed class RolesPermisosController(LeFilDbContext db) : CrudController<RolPermiso>(db)
{
    protected override string? PermisoEscritura => "usuarios.gestionar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/marcas")]
public sealed class MarcasController(LeFilDbContext db) : CrudController<Marca>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/tallas")]
public sealed class TallasController(LeFilDbContext db) : CrudController<Talla>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/colores")]
public sealed class ColoresController(LeFilDbContext db) : CrudController<Color>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/proveedores")]
public sealed class ProveedoresController(LeFilDbContext db) : CrudController<Proveedor>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/imagenes-producto")]
public sealed class ImagenesProductoController(LeFilDbContext db) : CrudController<ImagenProducto>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

// Solo lectura: las reservas se modifican en /api/reservas (ventas.crear), con validación de stock y vencimiento.
[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/reservas")]
public sealed class ReservasController(LeFilDbContext db) : CrudController<Reserva>(db) { }

// Solo lectura: los detalles se gestionan con la reserva completa.
[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/detalles-reserva")]
public sealed class DetallesReservaController(LeFilDbContext db) : CrudController<DetalleReserva>(db) { }

// Solo lectura: las ventas se registran en /api/ventas (descuenta stock y registra kardex).
[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/detalles-venta")]
public sealed class DetallesVentaController(LeFilDbContext db) : CrudController<DetalleVenta>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/cupones")]
public sealed class CuponesController(LeFilDbContext db) : CrudController<Cupon>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

// Solo lectura: los cupones de venta se registran al crear la venta.
[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/ventas-cupones")]
public sealed class VentasCuponesController(LeFilDbContext db) : CrudController<VentaCupon>(db) { }

// Solo lectura: los pagos se editan en /api/pagos/{id} (ventas.crear) con validación.
[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/pagos")]
public sealed class PagosController(LeFilDbContext db) : CrudController<Pago>(db) { }

[ApiController, Authorize, RequierePermiso("envios.gestionar"), Route("api/admin/envios")]
public sealed class EnviosController(LeFilDbContext db) : CrudController<Envio>(db)
{
    protected override string? PermisoEscritura => "envios.gestionar";
}

// Solo lectura: las compras se registran en /api/compras (ingresan stock y kardex).
[ApiController, Authorize, RequierePermiso("compras.recibir"), Route("api/admin/detalles-compra")]
public sealed class DetallesCompraController(LeFilDbContext db) : CrudController<DetalleCompra>(db) { }

// Solo lectura: el stock se modifica en /api/inventarios/ajustes (valida reservas y kardex).
[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/inventarios")]
public sealed class InventariosAdminController(LeFilDbContext db) : CrudController<Inventario>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/movimientos-inventario")]
public sealed class MovimientosInventarioController(LeFilDbContext db) : CrudController<MovimientoInventario>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/controles-inventario")]
public sealed class ControlesInventarioController(LeFilDbContext db) : CrudController<ControlOperacionInventario>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/kardex")]
public sealed class KardexController(LeFilDbContext db) : CrudController<KardexInventario>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/favoritos")]
public sealed class FavoritosController(LeFilDbContext db) : CrudController<Favorito>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/resenas")]
public sealed class ResenasController(LeFilDbContext db) : CrudController<Resena>(db)
{
    protected override string? PermisoEscritura => "catalogo.editar";
}
