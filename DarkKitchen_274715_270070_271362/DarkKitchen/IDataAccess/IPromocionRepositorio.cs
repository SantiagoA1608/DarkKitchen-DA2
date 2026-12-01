using Dominio;

namespace IDataAccess;

public interface IPromocionRepositorio : IRepositorio<Promocion>
{
    IEnumerable<Promocion> ObtenerVigentes(DateTime fecha);
    void AgregarProducto(Guid promocionId, Guid productoId);
    void QuitarProducto(Guid promocionId, Guid productoId);
}
