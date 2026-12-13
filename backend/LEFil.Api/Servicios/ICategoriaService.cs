using LEFil.Api.Dtos;
using LEFil.Api.Models;

namespace LEFil.Api.Servicios;

public interface ICategoriaService
{
    Task<List<Categoria>> ObtenerTodasAsync(CancellationToken cancellationToken);
    Task<Categoria?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken);
    Task<ResultadoServicio<Categoria>> CrearAsync(CategoriaRequest request, CancellationToken cancellationToken);
    Task<ResultadoServicio<bool>> ActualizarAsync(long id, CategoriaRequest request, CancellationToken cancellationToken);
    Task<ResultadoServicio<bool>> EliminarAsync(long id, CancellationToken cancellationToken);
}
