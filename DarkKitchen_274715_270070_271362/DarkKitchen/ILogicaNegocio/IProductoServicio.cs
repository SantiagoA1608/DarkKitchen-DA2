using Dominio;
using Dominio.Enums;

namespace ILogicaNegocio;

public interface IProductoServicio
{
    Producto Agregar(Producto producto, string emailUsuario);
    Producto Obtener(Guid id);
    IEnumerable<Producto> ObtenerTodos();
    IEnumerable<Producto> ObtenerActivos(string? lineaProducto,
        CategoriaProducto? categoria,
        string? nombre);
    IEnumerable<Producto> ObtenerPorFiltros(string? lineaProducto,
        CategoriaProducto? categoria,
        string? nombre);
    void Modificar(Producto producto, string emailUsuario);
    IEnumerable<Producto> ImportarProductos(string nombreImportador, Stream archivo, string emailUsuario);
}
