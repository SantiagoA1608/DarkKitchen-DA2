using Dominio;
using Dominio.Enums;

namespace IDataAccess;

public interface IProductoRepositorio : IRepositorio<Producto>
{
    public Producto? ObtenerPorCodigo(string codigo);
    IEnumerable<Producto> ObtenerPorFiltros(string? lineaProducto,
        CategoriaProducto? categoria,
        string? nombre);
}
