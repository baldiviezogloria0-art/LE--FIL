using System.Text;
using LEFil.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Data;

public class LeFilDbContext : DbContext
{
    public LeFilDbContext(DbContextOptions<LeFilDbContext> options) : base(options) { }

    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<Ubicacion> Ubicaciones => Set<Ubicacion>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<RolPermiso> RolesPermisos => Set<RolPermiso>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<DireccionCliente> DireccionesCliente => Set<DireccionCliente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Talla> Tallas => Set<Talla>();
    public DbSet<Color> Colores => Set<Color>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<VarianteProducto> VariantesProducto => Set<VarianteProducto>();
    public DbSet<ImagenProducto> ImagenesProducto => Set<ImagenProducto>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<DetalleReserva> DetallesReserva => Set<DetalleReserva>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<Cupon> Cupones => Set<Cupon>();
    public DbSet<VentaCupon> VentasCupones => Set<VentaCupon>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();
    public DbSet<Inventario> Inventarios => Set<Inventario>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<ControlOperacionInventario> ControlesInventario => Set<ControlOperacionInventario>();
    public DbSet<KardexInventario> KardexInventario => Set<KardexInventario>();
    public DbSet<Favorito> Favoritos => Set<Favorito>();
    public DbSet<Resena> Resenas => Set<Resena>();
    public DbSet<SesionRevocada> SesionesRevocadas => Set<SesionRevocada>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Convierte nombres de clases y propiedades a los nombres de la base (por ejemplo, IdProducto -> id_producto).
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.ClrType.Name));
            foreach (var property in entity.GetProperties())
            {
                modelBuilder.Entity(entity.ClrType).Property(property.Name).HasColumnName(ToSnakeCase(property.Name));
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        var result = new StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            if (char.IsUpper(name[i]) && i > 0) result.Append('_');
            result.Append(char.ToLowerInvariant(name[i]));
        }
        return result.ToString();
    }
}
