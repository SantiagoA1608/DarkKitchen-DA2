using DataAccess.Contexto;
using Dominio;
using Dominio.Enums;
using IDataAccess;

namespace DataAccess;

public class ProductoRepositorio(AppDbContext context) : Repositorio<Producto>(context), IProductoRepositorio
{
    public Producto? ObtenerPorCodigo(string codigo)
    {
        return Contexto.Productos.FirstOrDefault(p => p.Codigo == codigo);
    }

    public IEnumerable<Producto> ObtenerPorFiltros(string? lineaProducto,
        CategoriaProducto? categoria,
        string? nombre)
    {
        var query = Contexto.Productos.AsQueryable();

        if(!string.IsNullOrWhiteSpace(lineaProducto))
        {
            query = query.Where(p => p.LineaProducto == lineaProducto);
        }

        if(categoria.HasValue)
        {
            query = query.Where(p => p.Categoria == categoria.Value);
        }

        if(!string.IsNullOrWhiteSpace(nombre))
        {
            query = query.Where(p => p.Nombre != null && p.Nombre.Contains(nombre));
        }

        return query.ToList();
    }
}
