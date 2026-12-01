using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Productos.Modelos.Entrada;

public class ProductoRequest
{
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public int Precio { get; set; }
    public string? LineaProducto { get; set; }
    public CategoriaProducto Categoria { get; set; }
    public IEnumerable<string>? LinksImagenes { get; set; }
    public bool EstadoActivo { get; set; }

    public Producto ToEntity()
    {
        return new Producto
        {
            Codigo = Codigo,
            Nombre = Nombre,
            Descripcion = Descripcion,
            Precio = Precio,
            LineaProducto = LineaProducto,
            Categoria = Categoria,
            LinksImagenes = LinksImagenes,
            EstadoActivo = EstadoActivo
        };
    }
}
