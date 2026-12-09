using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LEFil.Api.Controllers;

// Estas rutas son para que el administrador pueda guardar, ver, editar y borrar datos sencillos.
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/departamentos")]
public sealed class DepartamentosController(LeFilDbContext db) : CrudController<Departamento>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/ciudades")]
public sealed class CiudadesController(LeFilDbContext db) : CrudController<Ciudad>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/ubicaciones")]
public sealed class UbicacionesController(LeFilDbContext db) : CrudController<Ubicacion>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/roles")]
public sealed class RolesController(LeFilDbContext db) : CrudController<Rol>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/permisos")]
public sealed class PermisosController(LeFilDbContext db) : CrudController<Permiso>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/roles-permisos")]
public sealed class RolesPermisosController(LeFilDbContext db) : CrudController<RolPermiso>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/clientes")]
public sealed class ClientesAdminController(LeFilDbContext db) : CrudController<Cliente>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/direcciones")]
public sealed class DireccionesController(LeFilDbContext db) : CrudController<DireccionCliente>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/categorias")]
public sealed class CategoriasController(LeFilDbContext db) : CrudController<Categoria>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/marcas")]
public sealed class MarcasController(LeFilDbContext db) : CrudController<Marca>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/tallas")]
public sealed class TallasController(LeFilDbContext db) : CrudController<Talla>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/colores")]
public sealed class ColoresController(LeFilDbContext db) : CrudController<Color>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/proveedores")]
public sealed class ProveedoresController(LeFilDbContext db) : CrudController<Proveedor>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/productos")]
public sealed class ProductosAdminController(LeFilDbContext db) : CrudController<Producto>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/variantes")]
public sealed class VariantesController(LeFilDbContext db) : CrudController<VarianteProducto>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/imagenes-producto")]
public sealed class ImagenesProductoController(LeFilDbContext db) : CrudController<ImagenProducto>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/reservas")]
public sealed class ReservasController(LeFilDbContext db) : CrudController<Reserva>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/detalles-reserva")]
public sealed class DetallesReservaController(LeFilDbContext db) : CrudController<DetalleReserva>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/detalles-venta")]
public sealed class DetallesVentaController(LeFilDbContext db) : CrudController<DetalleVenta>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/cupones")]
public sealed class CuponesController(LeFilDbContext db) : CrudController<Cupon>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/ventas-cupones")]
public sealed class VentasCuponesController(LeFilDbContext db) : CrudController<VentaCupon>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/pagos")]
public sealed class PagosController(LeFilDbContext db) : CrudController<Pago>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/envios")]
public sealed class EnviosController(LeFilDbContext db) : CrudController<Envio>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/detalles-compra")]
public sealed class DetallesCompraController(LeFilDbContext db) : CrudController<DetalleCompra>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/inventarios")]
public sealed class InventariosAdminController(LeFilDbContext db) : CrudController<Inventario>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/movimientos-inventario")]
public sealed class MovimientosInventarioController(LeFilDbContext db) : CrudController<MovimientoInventario>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/controles-inventario")]
public sealed class ControlesInventarioController(LeFilDbContext db) : CrudController<ControlOperacionInventario>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/kardex")]
public sealed class KardexController(LeFilDbContext db) : CrudController<KardexInventario>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/favoritos")]
public sealed class FavoritosController(LeFilDbContext db) : CrudController<Favorito>(db) { }
[ApiController, Authorize(Roles = "ADMINISTRADOR"), Route("api/admin/resenas")]
public sealed class ResenasController(LeFilDbContext db) : CrudController<Resena>(db) { }
