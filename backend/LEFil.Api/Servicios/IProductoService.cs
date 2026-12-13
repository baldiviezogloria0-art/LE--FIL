using LEFil.Api.Dtos;
using LEFil.Api.Models;

namespace LEFil.Api.Servicios;

public interface IProductoService
{
    Task<List<ProductoResumenDto>> ObtenerTodosAsync(CancellationToken cancellationToken);
    Task<ProductoResumenDto?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken);
    Task<ResultadoServicio<Producto>> CrearAsync(ProductoRequest request, CancellationToken cancellationToken);
    Task<ResultadoServicio<bool>> ActualizarAsync(long id, ProductoRequest request, CancellationToken cancellationToken);
    Task<ResultadoServicio<bool>> CambiarEstadoAsync(long id, CambiarEstadoProductoRequest request, CancellationToken cancellationToken);
    Task<ResultadoServicio<bool>> EliminarAsync(long id, CancellationToken cancellationToken);
}
