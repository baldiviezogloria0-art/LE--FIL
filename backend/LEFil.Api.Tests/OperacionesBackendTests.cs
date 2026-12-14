using System.Security.Claims;
using LEFil.Api.Controllers;
using LEFil.Api.Data;
using LEFil.Api.Dtos;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LEFil.Api.Tests;

public class OperacionesBackendTests
{
    private static LeFilDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<LeFilDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new LeFilDbContext(options);
    }

    private static async Task<(Cliente Cliente, VarianteProducto Variante, Inventario Inventario)> SembrarPrenda(LeFilDbContext db, int stock)
    {
        var cliente = new Cliente { IdUsuario = 1 };
        var variante = new VarianteProducto
        {
            IdProducto = 1, IdTalla = 1, IdColor = 1, Sku = "SKU-TEST",
            Procedencia = Procedencia.BOLIVIA, Precio = 50m, Costo = 20m, Estado = EstadoRegistro.ACTIVO
        };
        var ubicacion = new Ubicacion { IdCiudad = 1, Nombre = "Tienda", Tipo = TipoUbicacion.TIENDA, Estado = EstadoRegistro.ACTIVO };
        db.Clientes.Add(cliente);
        db.VariantesProducto.Add(variante);
        db.Ubicaciones.Add(ubicacion);
        await db.SaveChangesAsync();
        var inventario = new Inventario
        {
            IdVariante = variante.IdVariante, IdUbicacion = ubicacion.IdUbicacion,
            Stock = stock, FechaActualizacion = DateTime.UtcNow
        };
        db.Inventarios.Add(inventario);
        await db.SaveChangesAsync();
        return (cliente, variante, inventario);
    }

    private static ReservaRequest Reserva(Cliente cliente, VarianteProducto variante, int cantidad, EstadoReserva estado = EstadoReserva.PENDIENTE) =>
        new(cliente.IdCliente, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(7), estado,
            [new ReservaDetalleRequest(variante.IdVariante, cantidad)], null);

    [Fact]
    public async Task CrearReserva_RechazaCantidadQueExcedeStockLibre()
    {
        using var db = CrearContexto();
        var (cliente, variante, _) = await SembrarPrenda(db, 1);
        var existente = new Reserva
        {
            IdCliente = cliente.IdCliente, FechaReserva = DateTime.UtcNow,
            FechaVencimiento = DateTime.UtcNow.AddDays(7), Estado = EstadoReserva.CONFIRMADA
        };
        db.Reservas.Add(existente);
        await db.SaveChangesAsync();
        db.DetallesReserva.Add(new DetalleReserva { IdReserva = existente.IdReserva, IdVariante = variante.IdVariante, Cantidad = 1, PrecioUnitario = variante.Precio });
        await db.SaveChangesAsync();

        var controller = new ReservasOperacionesController(db);
        var resultado = await controller.Crear(Reserva(cliente, variante, 1), CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(resultado);
        Assert.Equal(1, await db.Reservas.CountAsync());
    }

    [Fact]
    public async Task CrearReserva_AceptaCantidadDentroDelStockDisponible()
    {
        using var db = CrearContexto();
        var (cliente, variante, _) = await SembrarPrenda(db, 2);

        var controller = new ReservasOperacionesController(db);
        var resultado = await controller.Crear(Reserva(cliente, variante, 1), CancellationToken.None);

        Assert.IsType<CreatedAtActionResult>(resultado);
        Assert.Equal(1, await db.Reservas.CountAsync());
        Assert.Equal(variante.Precio, (await db.DetallesReserva.SingleAsync()).PrecioUnitario);
    }

    [Fact]
    public async Task VentaSinReserva_RechazaStockApartado()
    {
        using var db = CrearContexto();
        var (cliente, variante, inventario) = await SembrarPrenda(db, 1);
        var reserva = new Reserva
        {
            IdCliente = cliente.IdCliente, FechaReserva = DateTime.UtcNow,
            FechaVencimiento = DateTime.UtcNow.AddDays(7), Estado = EstadoReserva.PENDIENTE
        };
        db.Reservas.Add(reserva);
        await db.SaveChangesAsync();
        db.DetallesReserva.Add(new DetalleReserva { IdReserva = reserva.IdReserva, IdVariante = variante.IdVariante, Cantidad = 1, PrecioUnitario = variante.Precio });
        await db.SaveChangesAsync();

        var controller = CrearVentasController(db);
        var request = new CrearVentaRequest(cliente.IdCliente, inventario.IdUbicacion, MetodoPago.EFECTIVO,
            [new VentaDetalleRequest(variante.IdVariante, 1)]);
        var resultado = await controller.Create(request, CancellationToken.None);

        Assert.IsType<ConflictObjectResult>(resultado);
        Assert.Equal(1, (await db.Inventarios.SingleAsync()).Stock);
        Assert.Empty(await db.Ventas.ToListAsync());
    }

    [Fact]
    public async Task VentaConReserva_ConvierteReservaYDescuentaStock()
    {
        using var db = CrearContexto();
        var (cliente, variante, inventario) = await SembrarPrenda(db, 1);
        var reserva = new Reserva
        {
            IdCliente = cliente.IdCliente, FechaReserva = DateTime.UtcNow,
            FechaVencimiento = DateTime.UtcNow.AddDays(7), Estado = EstadoReserva.PENDIENTE
        };
        db.Reservas.Add(reserva);
        await db.SaveChangesAsync();
        db.DetallesReserva.Add(new DetalleReserva { IdReserva = reserva.IdReserva, IdVariante = variante.IdVariante, Cantidad = 1, PrecioUnitario = variante.Precio });
        await db.SaveChangesAsync();

        var controller = CrearVentasController(db);
        var request = new CrearVentaRequest(cliente.IdCliente, inventario.IdUbicacion, MetodoPago.EFECTIVO,
            [new VentaDetalleRequest(variante.IdVariante, 1)], IdReserva: reserva.IdReserva);
        var resultado = await controller.Create(request, CancellationToken.None);

        Assert.IsType<OkObjectResult>(resultado);
        Assert.Equal(EstadoReserva.CONVERTIDA_VENTA, (await db.Reservas.SingleAsync()).Estado);
        Assert.Equal(0, (await db.Inventarios.SingleAsync()).Stock);
        Assert.Single(await db.Pagos.ToListAsync());
    }

    [Fact]
    public async Task ActualizarPago_CambiaMetodoEstadoYReferencia()
    {
        using var db = CrearContexto();
        var pago = new Pago
        {
            IdVenta = 1, FechaPago = DateTime.UtcNow, Monto = 50m,
            Metodo = MetodoPago.EFECTIVO, Estado = EstadoPago.PENDIENTE
        };
        db.Pagos.Add(pago);
        await db.SaveChangesAsync();

        var controller = new PagosOperacionesController(db);
        var resultado = await controller.Actualizar(pago.IdPago,
            new ActualizarPagoRequest(MetodoPago.QR, EstadoPago.CONFIRMADO, " op-123 "), CancellationToken.None);

        Assert.IsType<NoContentResult>(resultado);
        var actualizado = await db.Pagos.SingleAsync();
        Assert.Equal(MetodoPago.QR, actualizado.Metodo);
        Assert.Equal(EstadoPago.CONFIRMADO, actualizado.Estado);
        Assert.Equal("op-123", actualizado.Referencia);
    }

    private static VentasController CrearVentasController(LeFilDbContext db)
    {
        var controller = new VentasController(db);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim(ClaimTypes.NameIdentifier, "1")], "test"))
            }
        };
        return controller;
    }
}
