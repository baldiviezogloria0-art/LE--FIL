using LEFil.Api.Data;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LEFil.Api.Controllers;

// Rutas de administración para tablas sencillas.
// Se usa RequierePermiso para validar permisos reales desde PostgreSQL.
[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/departamentos")]
public sealed class DepartamentosController(LeFilDbContext db) : CrudController<Departamento>(db) { }

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/ciudades")]
public sealed class CiudadesController(LeFilDbContext db) : CrudController<Ciudad>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/ubicaciones")]
public sealed class UbicacionesController(LeFilDbContext db) : CrudController<Ubicacion>(db) { }

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/roles")]
public sealed class RolesController(LeFilDbContext db) : CrudController<Rol>(db) { }

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/permisos")]
public sealed class PermisosController(LeFilDbContext db) : CrudController<Permiso>(db) { }

[ApiController, Authorize, RequierePermiso("usuarios.gestionar"), Route("api/admin/roles-permisos")]
public sealed class RolesPermisosController(LeFilDbContext db) : CrudController<RolPermiso>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/marcas")]
public sealed class MarcasController(LeFilDbContext db) : CrudController<Marca>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/tallas")]
public sealed class TallasController(LeFilDbContext db) : CrudController<Talla>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/colores")]
public sealed class ColoresController(LeFilDbContext db) : CrudController<Color>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/proveedores")]
public sealed class ProveedoresController(LeFilDbContext db) : CrudController<Proveedor>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/imagenes-producto")]
public sealed class ImagenesProductoController(LeFilDbContext db) : CrudController<ImagenProducto>(db) { }

[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/reservas")]
public sealed class ReservasController(LeFilDbContext db) : CrudController<Reserva>(db) { }

[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/detalles-reserva")]
public sealed class DetallesReservaController(LeFilDbContext db) : CrudController<DetalleReserva>(db) { }

[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/detalles-venta")]
public sealed class DetallesVentaController(LeFilDbContext db) : CrudController<DetalleVenta>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.editar"), Route("api/admin/cupones")]
public sealed class CuponesController(LeFilDbContext db) : CrudController<Cupon>(db) { }

[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/ventas-cupones")]
public sealed class VentasCuponesController(LeFilDbContext db) : CrudController<VentaCupon>(db) { }

[ApiController, Authorize, RequierePermiso("ventas.ver"), Route("api/admin/pagos")]
public sealed class PagosController(LeFilDbContext db) : CrudController<Pago>(db) { }

[ApiController, Authorize, RequierePermiso("envios.gestionar"), Route("api/admin/envios")]
public sealed class EnviosController(LeFilDbContext db) : CrudController<Envio>(db) { }

[ApiController, Authorize, RequierePermiso("compras.recibir"), Route("api/admin/detalles-compra")]
public sealed class DetallesCompraController(LeFilDbContext db) : CrudController<DetalleCompra>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/inventarios")]
public sealed class InventariosAdminController(LeFilDbContext db) : CrudController<Inventario>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/movimientos-inventario")]
public sealed class MovimientosInventarioController(LeFilDbContext db) : CrudController<MovimientoInventario>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/controles-inventario")]
public sealed class ControlesInventarioController(LeFilDbContext db) : CrudController<ControlOperacionInventario>(db) { }

[ApiController, Authorize, RequierePermiso("inventario.ver"), Route("api/admin/kardex")]
public sealed class KardexController(LeFilDbContext db) : CrudController<KardexInventario>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.ver"), Route("api/admin/favoritos")]
public sealed class FavoritosController(LeFilDbContext db) : CrudController<Favorito>(db) { }

[ApiController, Authorize, RequierePermiso("catalogo.ver"), Route("api/admin/resenas")]
public sealed class ResenasController(LeFilDbContext db) : CrudController<Resena>(db) { }
