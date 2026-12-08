using LEFil.Api.Data;
using LEFil.Api.Models;

namespace LEFil.Api.Controllers;

// Cada controlador hereda las operaciones comunes del controlador base.
// Por ejemplo, ProductosController ya tiene listar, buscar, crear, editar y borrar.
public class RolesController : AdminCrudController<Rol>
{
    public RolesController(LeFilDbContext db) : base(db) { }
}

public class DireccionesClientesController : AdminCrudController<DireccionCliente>
{
    public DireccionesClientesController(LeFilDbContext db) : base(db) { }
}

public class CategoriasController : PublicCatalogCrudController<Categoria>
{
    public CategoriasController(LeFilDbContext db) : base(db) { }
}

public class MarcasController : PublicCatalogCrudController<Marca>
{
    public MarcasController(LeFilDbContext db) : base(db) { }
}

public class ProveedoresController : AdminCrudController<Proveedor>
{
    public ProveedoresController(LeFilDbContext db) : base(db) { }
}

public class ProductosController : PublicCatalogCrudController<Producto>
{
    public ProductosController(LeFilDbContext db) : base(db) { }
}

public class VariantesProductosController : AdminCrudController<VarianteProducto>
{
    public VariantesProductosController(LeFilDbContext db) : base(db) { }
}

public class ImagenesProductosController : AdminCrudController<ImagenProducto>
{
    public ImagenesProductosController(LeFilDbContext db) : base(db) { }
}

public class UbicacionesController : AdminCrudController<Ubicacion>
{
    public UbicacionesController(LeFilDbContext db) : base(db) { }
}

public class ReservasController : AdminCrudController<Reserva>
{
    public ReservasController(LeFilDbContext db) : base(db) { }
}

public class DetallesReservasController : AdminCrudController<DetalleReserva>
{
    public DetallesReservasController(LeFilDbContext db) : base(db) { }
}

public class EnviosController : AdminCrudController<Envio>
{
    public EnviosController(LeFilDbContext db) : base(db) { }
}

public class CuponesController : AdminCrudController<Cupon>
{
    public CuponesController(LeFilDbContext db) : base(db) { }
}

public class VentasCuponesController : AdminCrudController<VentaCupon>
{
    public VentasCuponesController(LeFilDbContext db) : base(db) { }
}

public class FavoritosController : AdminCrudController<Favorito>
{
    public FavoritosController(LeFilDbContext db) : base(db) { }
}

public class ResenasController : AdminCrudController<Resena>
{
    public ResenasController(LeFilDbContext db) : base(db) { }
}
