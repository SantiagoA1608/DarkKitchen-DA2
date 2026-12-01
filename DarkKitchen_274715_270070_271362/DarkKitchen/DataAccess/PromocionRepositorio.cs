using DataAccess.Contexto;
using Dominio;
using IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class PromocionRepositorio(AppDbContext context) : Repositorio<Promocion>(context), IPromocionRepositorio
{
    public override Promocion? Obtener(Guid id)
    {
        return Contexto.Promociones.Include(p => p.Productos).FirstOrDefault(p => p.Id == id);
    }

    public override IEnumerable<Promocion> ObtenerTodos()
    {
        return Contexto.Promociones.Include(p => p.Productos).ToList();
    }

    public IEnumerable<Promocion> ObtenerVigentes(DateTime fecha)
    {
        return Contexto.Promociones
            .Include(p => p.Productos)
            .Where(p => p.FechaDesde <= fecha && p.FechaHasta >= fecha)
            .ToList();
    }

    public void AgregarProducto(Guid promocionId, Guid productoId)
    {
        var promocion = Contexto.Promociones.Include(p => p.Productos).FirstOrDefault(p => p.Id == promocionId);
        var producto = Contexto.Productos.Find(productoId);
        if(promocion == null || producto == null)
        {
            return;
        }

        promocion.Productos.Add(producto);
        Contexto.SaveChanges();
    }

    public void QuitarProducto(Guid promocionId, Guid productoId)
    {
        var promocion = Contexto.Promociones.Include(p => p.Productos).FirstOrDefault(p => p.Id == promocionId);
        var producto = promocion?.Productos.FirstOrDefault(p => p.Id == productoId);
        if(promocion == null || producto == null)
        {
            return;
        }

        promocion.Productos.Remove(producto);
        Contexto.SaveChanges();
    }
}
