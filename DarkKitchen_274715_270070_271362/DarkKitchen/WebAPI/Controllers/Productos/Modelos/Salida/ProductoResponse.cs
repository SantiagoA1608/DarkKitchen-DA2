using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Productos.Modelos.Salida;

public class ProductoResponse(Producto producto)
{
    public Guid Id { get; set; } = producto.Id;
    public string? Codigo { get; set; } = producto.Codigo;
    public string? Nombre { get; set; } = producto.Nombre;
    public string? Descripcion { get; set; } = producto.Descripcion;
    public int Precio { get; set; } = producto.Precio;
    public string? LineaProducto { get; set; } = producto.LineaProducto;
    public CategoriaProducto Categoria { get; set; } = producto.Categoria;
    public IEnumerable<string>? LinksImagenes { get; set; } = producto.LinksImagenes;
    public bool EstadoActivo { get; set; } = producto.EstadoActivo;
}
