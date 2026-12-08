using LEFil.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace LEFil.Api.Data;

public sealed class LeFilDbContext : DbContext
{
    public LeFilDbContext(DbContextOptions<LeFilDbContext> options) : base(options)
    {
    }

    public DbSet<Rol> Rols => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<DireccionCliente> DireccionClientes => Set<DireccionCliente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Proveedor> Proveedors => Set<Proveedor>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<VarianteProducto> VarianteProductos => Set<VarianteProducto>();
    public DbSet<ImagenProducto> ImagenProductos => Set<ImagenProducto>();
    public DbSet<Ubicacion> Ubicacions => Set<Ubicacion>();
    public DbSet<Inventario> Inventarios => Set<Inventario>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<DetalleReserva> DetalleReservas => Set<DetalleReserva>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetalleVentas => Set<DetalleVenta>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<MovimientoInventario> MovimientoInventarios => Set<MovimientoInventario>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetalleCompras => Set<DetalleCompra>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<Cupon> Cupons => Set<Cupon>();
    public DbSet<VentaCupon> VentaCupons => Set<VentaCupon>();
    public DbSet<Favorito> Favoritos => Set<Favorito>();
    public DbSet<Resena> Resenas => Set<Resena>();
    public DbSet<ControlOperacionInventario> ControlOperacionInventarios => Set<ControlOperacionInventario>();
    public DbSet<KardexInventario> KardexInventarios => Set<KardexInventario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Usuario>().HasOne<Rol>().WithMany().HasForeignKey("IdRol").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Cliente>().HasOne<Usuario>().WithOne().HasForeignKey("IdUsuario").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DireccionCliente>().HasOne<Cliente>().WithMany().HasForeignKey("IdCliente").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Producto>().HasOne<Categoria>().WithMany().HasForeignKey("IdCategoria").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Producto>().HasOne<Marca>().WithMany().HasForeignKey("IdMarca").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<VarianteProducto>().HasOne<Producto>().WithMany().HasForeignKey("IdProducto").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ImagenProducto>().HasOne<Producto>().WithMany().HasForeignKey("IdProducto").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Inventario>().HasOne<VarianteProducto>().WithMany().HasForeignKey("IdVariante").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Inventario>().HasOne<Ubicacion>().WithMany().HasForeignKey("IdUbicacion").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Reserva>().HasOne<Cliente>().WithMany().HasForeignKey("IdCliente").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleReserva>().HasOne<Reserva>().WithMany().HasForeignKey("IdReserva").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleReserva>().HasOne<VarianteProducto>().WithMany().HasForeignKey("IdVariante").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Venta>().HasOne<Cliente>().WithMany().HasForeignKey("IdCliente").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Venta>().HasOne<Usuario>().WithMany().HasForeignKey("IdUsuario").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleVenta>().HasOne<Venta>().WithMany().HasForeignKey("IdVenta").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleVenta>().HasOne<VarianteProducto>().WithMany().HasForeignKey("IdVariante").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Pago>().HasOne<Venta>().WithMany().HasForeignKey("IdVenta").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<MovimientoInventario>().HasOne<VarianteProducto>().WithMany().HasForeignKey("IdVariante").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<MovimientoInventario>().HasOne<Ubicacion>().WithMany().HasForeignKey("IdUbicacion").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<MovimientoInventario>().HasOne<Usuario>().WithMany().HasForeignKey("IdUsuario").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Compra>().HasOne<Proveedor>().WithMany().HasForeignKey("IdProveedor").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Compra>().HasOne<Usuario>().WithMany().HasForeignKey("IdUsuario").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleCompra>().HasOne<Compra>().WithMany().HasForeignKey("IdCompra").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DetalleCompra>().HasOne<VarianteProducto>().WithMany().HasForeignKey("IdVariante").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Envio>().HasOne<Venta>().WithOne().HasForeignKey("IdVenta").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Envio>().HasOne<DireccionCliente>().WithMany().HasForeignKey("IdDireccion").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<VentaCupon>().HasOne<Venta>().WithMany().HasForeignKey("IdVenta").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<VentaCupon>().HasOne<Cupon>().WithMany().HasForeignKey("IdCupon").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Favorito>().HasOne<Cliente>().WithMany().HasForeignKey("IdCliente").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Favorito>().HasOne<Producto>().WithMany().HasForeignKey("IdProducto").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Resena>().HasOne<Cliente>().WithMany().HasForeignKey("IdCliente").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Resena>().HasOne<Producto>().WithMany().HasForeignKey("IdProducto").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlOperacionInventario>().HasOne<Ubicacion>().WithMany().HasForeignKey("IdUbicacion").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ControlOperacionInventario>().HasOne<Usuario>().WithMany().HasForeignKey("IdUsuario").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<KardexInventario>().HasOne<MovimientoInventario>().WithMany().HasForeignKey("IdMovimiento").OnDelete(DeleteBehavior.Restrict);

        // Cambia nombres como IdProducto a id_producto para que coincidan con el diagrama.
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                var columnName = ToSnakeCase(property.Name);
                modelBuilder.Entity(entity.ClrType).Property(property.Name).HasColumnName(columnName);
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        var result = new StringBuilder();

        for (int i = 0; i < name.Length; i++)
        {
            char letter = name[i];
            if (char.IsUpper(letter) && i > 0)
            {
                result.Append('_');
            }
            result.Append(char.ToLowerInvariant(letter));
        }

        return result.ToString();
    }
}
