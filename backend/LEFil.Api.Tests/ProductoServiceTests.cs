using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Tests;

public class ProductoServiceTests
{
    private static LeFilDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<LeFilDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new LeFilDbContext(options);
    }

    private static async Task<(Categoria Categoria, Marca Marca)> SembrarCatalogoAsync(LeFilDbContext db)
    {
        var categoria = new Categoria { Nombre = "Camisas", Estado = EstadoRegistro.ACTIVO };
        var marca = new Marca { Nombre = "Marca de prueba", Estado = EstadoRegistro.ACTIVO };
        db.Categorias.Add(categoria);
        db.Marcas.Add(marca);
        await db.SaveChangesAsync();
        return (categoria, marca);
    }

    private static ProductoRequest CrearRequest(long idCategoria, long idMarca, string nombre = "Camisa clásica")
    {
        return new ProductoRequest
        {
            IdCategoria = idCategoria,
            IdMarca = idMarca,
            Nombre = nombre,
            Descripcion = "Descripción de prueba",
            PublicoObjetivo = PublicoObjetivo.UNISEX,
            Estado = EstadoRegistro.ACTIVO
        };
    }

    [Fact]
    public async Task CrearAsync_GuardaProducto_CuandoCategoriaYMarcaExisten()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        var service = new ProductoService(db);

        var resultado = await service.CrearAsync(CrearRequest(categoria.IdCategoria, marca.IdMarca), CancellationToken.None);

        Assert.True(resultado.Exito);
        Assert.NotNull(resultado.Dato);
        Assert.Equal("Camisa clásica", resultado.Dato!.Nombre);
        Assert.Equal(1, await db.Productos.CountAsync());
    }

    [Fact]
    public async Task CrearAsync_DevuelveError_CuandoCategoriaNoExiste()
    {
        using var db = CrearContexto();
        var (_, marca) = await SembrarCatalogoAsync(db);
        var service = new ProductoService(db);

        var resultado = await service.CrearAsync(CrearRequest(99, marca.IdMarca), CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.Equal("La categoría seleccionada no existe.", resultado.Mensaje);
        Assert.Equal(0, await db.Productos.CountAsync());
    }

    [Fact]
    public async Task CrearAsync_DevuelveError_CuandoMarcaNoExiste()
    {
        using var db = CrearContexto();
        var (categoria, _) = await SembrarCatalogoAsync(db);
        var service = new ProductoService(db);

        var resultado = await service.CrearAsync(CrearRequest(categoria.IdCategoria, 99), CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.Equal("La marca seleccionada no existe.", resultado.Mensaje);
        Assert.Equal(0, await db.Productos.CountAsync());
    }

    [Fact]
    public async Task ObtenerPorIdAsync_IncluyeCategoriaYMarca()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        var producto = new Producto
        {
            IdCategoria = categoria.IdCategoria,
            IdMarca = marca.IdMarca,
            Nombre = "Camisa clásica",
            Estado = EstadoRegistro.ACTIVO,
            FechaCreacion = DateTime.UtcNow
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        var service = new ProductoService(db);
        var resultado = await service.ObtenerPorIdAsync(producto.IdProducto, CancellationToken.None);

        Assert.NotNull(resultado);
        Assert.Equal("Camisas", resultado!.Categoria);
        Assert.Equal("Marca de prueba", resultado.Marca);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_DevuelveNull_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var service = new ProductoService(db);

        var producto = await service.ObtenerPorIdAsync(99, CancellationToken.None);

        Assert.Null(producto);
    }

    [Fact]
    public async Task ObtenerTodosAsync_DevuelveProductosOrdenadosPorNombre()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        db.Productos.AddRange(
            new Producto { IdCategoria = categoria.IdCategoria, IdMarca = marca.IdMarca, Nombre = "Zapatos", Estado = EstadoRegistro.ACTIVO, FechaCreacion = DateTime.UtcNow },
            new Producto { IdCategoria = categoria.IdCategoria, IdMarca = marca.IdMarca, Nombre = "Camisa", Estado = EstadoRegistro.ACTIVO, FechaCreacion = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = new ProductoService(db);
        var productos = await service.ObtenerTodosAsync(CancellationToken.None);

        Assert.Equal(2, productos.Count);
        Assert.Equal("Camisa", productos[0].Nombre);
        Assert.Equal("Zapatos", productos[1].Nombre);
    }

    [Fact]
    public async Task ActualizarAsync_ActualizaLosDatos()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        var producto = new Producto
        {
            IdCategoria = categoria.IdCategoria,
            IdMarca = marca.IdMarca,
            Nombre = "Camisa clásica",
            Estado = EstadoRegistro.ACTIVO,
            FechaCreacion = DateTime.UtcNow
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        var service = new ProductoService(db);
        var request = CrearRequest(categoria.IdCategoria, marca.IdMarca, "Camisa nueva");
        request.Estado = EstadoRegistro.INACTIVO;

        var resultado = await service.ActualizarAsync(producto.IdProducto, request, CancellationToken.None);

        Assert.True(resultado.Exito);
        var actualizado = await db.Productos.FindAsync(producto.IdProducto);
        Assert.NotNull(actualizado);
        Assert.Equal("Camisa nueva", actualizado!.Nombre);
        Assert.Equal(EstadoRegistro.INACTIVO, actualizado.Estado);
    }

    [Fact]
    public async Task ActualizarAsync_DevuelveNoEncontrado_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        var service = new ProductoService(db);

        var resultado = await service.ActualizarAsync(99, CrearRequest(categoria.IdCategoria, marca.IdMarca), CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.True(resultado.NoEncontrado);
        Assert.Equal("No se encontró el producto.", resultado.Mensaje);
    }

    [Fact]
    public async Task CambiarEstadoAsync_CambiaElEstado()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        var producto = new Producto
        {
            IdCategoria = categoria.IdCategoria,
            IdMarca = marca.IdMarca,
            Nombre = "Camisa clásica",
            Estado = EstadoRegistro.ACTIVO,
            FechaCreacion = DateTime.UtcNow
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        var service = new ProductoService(db);
        var resultado = await service.CambiarEstadoAsync(
            producto.IdProducto,
            new CambiarEstadoProductoRequest { Estado = EstadoRegistro.INACTIVO },
            CancellationToken.None);

        Assert.True(resultado.Exito);
        var actualizado = await db.Productos.FindAsync(producto.IdProducto);
        Assert.Equal(EstadoRegistro.INACTIVO, actualizado!.Estado);
    }

    [Fact]
    public async Task CambiarEstadoAsync_DevuelveNoEncontrado_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var service = new ProductoService(db);

        var resultado = await service.CambiarEstadoAsync(
            99,
            new CambiarEstadoProductoRequest { Estado = EstadoRegistro.INACTIVO },
            CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.True(resultado.NoEncontrado);
        Assert.Equal("No se encontró el producto.", resultado.Mensaje);
    }

    [Fact]
    public async Task EliminarAsync_EliminaElProducto()
    {
        using var db = CrearContexto();
        var (categoria, marca) = await SembrarCatalogoAsync(db);
        var producto = new Producto
        {
            IdCategoria = categoria.IdCategoria,
            IdMarca = marca.IdMarca,
            Nombre = "Camisa clásica",
            Estado = EstadoRegistro.ACTIVO,
            FechaCreacion = DateTime.UtcNow
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();

        var service = new ProductoService(db);
        var resultado = await service.EliminarAsync(producto.IdProducto, CancellationToken.None);

        Assert.True(resultado.Exito);
        Assert.Equal(0, await db.Productos.CountAsync());
    }

    [Fact]
    public async Task EliminarAsync_DevuelveNoEncontrado_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var service = new ProductoService(db);

        var resultado = await service.EliminarAsync(99, CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.True(resultado.NoEncontrado);
        Assert.Equal("No se encontró el producto.", resultado.Mensaje);
    }
}
