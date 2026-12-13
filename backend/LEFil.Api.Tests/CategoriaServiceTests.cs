using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.EntityFrameworkCore;

namespace LEFil.Api.Tests;

public class CategoriaServiceTests
{
    private static LeFilDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<LeFilDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new LeFilDbContext(options);
    }

    private static CategoriaRequest CrearRequest(string nombre)
    {
        return new CategoriaRequest
        {
            Nombre = nombre,
            Descripcion = "Descripción de prueba",
            Estado = EstadoRegistro.ACTIVO
        };
    }

    [Fact]
    public async Task CrearAsync_GuardaCategoria_CuandoNombreNoExiste()
    {
        using var db = CrearContexto();
        var service = new CategoriaService(db);

        var resultado = await service.CrearAsync(CrearRequest("Camisas"), CancellationToken.None);

        Assert.True(resultado.Exito);
        Assert.NotNull(resultado.Dato);
        Assert.Equal("Camisas", resultado.Dato!.Nombre);
        Assert.Equal(1, await db.Categorias.CountAsync());
    }

    [Fact]
    public async Task CrearAsync_DevuelveConflicto_CuandoNombreEstaDuplicado()
    {
        using var db = CrearContexto();
        db.Categorias.Add(new Categoria { Nombre = "Camisas", Estado = EstadoRegistro.ACTIVO });
        await db.SaveChangesAsync();

        var service = new CategoriaService(db);
        var resultado = await service.CrearAsync(CrearRequest("camisas"), CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.True(resultado.Conflicto);
        Assert.Equal("Ya existe una categoría con ese nombre.", resultado.Mensaje);
        Assert.Equal(1, await db.Categorias.CountAsync());
    }

    [Fact]
    public async Task ObtenerPorIdAsync_DevuelveNull_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var service = new CategoriaService(db);

        var categoria = await service.ObtenerPorIdAsync(99, CancellationToken.None);

        Assert.Null(categoria);
    }

    [Fact]
    public async Task ObtenerTodasAsync_DevuelveCategoriasOrdenadasPorNombre()
    {
        using var db = CrearContexto();
        db.Categorias.AddRange(
            new Categoria { Nombre = "Zapatos", Estado = EstadoRegistro.ACTIVO },
            new Categoria { Nombre = "Camisas", Estado = EstadoRegistro.ACTIVO });
        await db.SaveChangesAsync();

        var service = new CategoriaService(db);
        var categorias = await service.ObtenerTodasAsync(CancellationToken.None);

        Assert.Equal(2, categorias.Count);
        Assert.Equal("Camisas", categorias[0].Nombre);
        Assert.Equal("Zapatos", categorias[1].Nombre);
    }

    [Fact]
    public async Task ActualizarAsync_ActualizaLosDatos()
    {
        using var db = CrearContexto();
        var categoria = new Categoria { Nombre = "Camisas", Estado = EstadoRegistro.ACTIVO };
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();

        var service = new CategoriaService(db);
        var request = new CategoriaRequest
        {
            Nombre = "Camisas manga larga",
            Descripcion = "Nueva descripción",
            Estado = EstadoRegistro.INACTIVO
        };

        var resultado = await service.ActualizarAsync(categoria.IdCategoria, request, CancellationToken.None);

        Assert.True(resultado.Exito);
        var actualizada = await db.Categorias.FindAsync(categoria.IdCategoria);
        Assert.NotNull(actualizada);
        Assert.Equal("Camisas manga larga", actualizada!.Nombre);
        Assert.Equal(EstadoRegistro.INACTIVO, actualizada.Estado);
    }

    [Fact]
    public async Task ActualizarAsync_DevuelveNoEncontrado_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var service = new CategoriaService(db);

        var resultado = await service.ActualizarAsync(99, CrearRequest("Camisas"), CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.True(resultado.NoEncontrado);
        Assert.Equal("No se encontró la categoría.", resultado.Mensaje);
    }

    [Fact]
    public async Task EliminarAsync_EliminaLaCategoria()
    {
        using var db = CrearContexto();
        var categoria = new Categoria { Nombre = "Camisas", Estado = EstadoRegistro.ACTIVO };
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();

        var service = new CategoriaService(db);
        var resultado = await service.EliminarAsync(categoria.IdCategoria, CancellationToken.None);

        Assert.True(resultado.Exito);
        Assert.Equal(0, await db.Categorias.CountAsync());
    }

    [Fact]
    public async Task EliminarAsync_DevuelveNoEncontrado_CuandoNoExiste()
    {
        using var db = CrearContexto();
        var service = new CategoriaService(db);

        var resultado = await service.EliminarAsync(99, CancellationToken.None);

        Assert.False(resultado.Exito);
        Assert.True(resultado.NoEncontrado);
        Assert.Equal("No se encontró la categoría.", resultado.Mensaje);
    }
}
