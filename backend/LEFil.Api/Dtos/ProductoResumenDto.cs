using LEFil.Api.Models;

namespace LEFil.Api.Dtos;

// Datos del producto que ya devolvía el controlador administrativo (categoría y marca incluidas).
public class ProductoResumenDto
{
    public long IdProducto { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public PublicoObjetivo PublicoObjetivo { get; set; }
    public EstadoRegistro Estado { get; set; }
    public long IdCategoria { get; set; }
    public string Categoria { get; set; } = "";
    public long IdMarca { get; set; }
    public string? Marca { get; set; }
}
