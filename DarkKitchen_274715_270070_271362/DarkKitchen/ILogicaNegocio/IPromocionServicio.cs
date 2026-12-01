using Dominio;

namespace ILogicaNegocio;

public interface IPromocionServicio
{
    Promocion Agregar(Promocion promocion, string emailUsuario);
    Promocion Obtener(Guid id);
    IEnumerable<Promocion> ObtenerTodos();
    IEnumerable<Promocion> ObtenerVigentes(DateTime fecha);
    void Modificar(Promocion promocion, string emailUsuario);
    void AgregarProducto(Guid promocionId, Guid productoId);
    void QuitarProducto(Guid promocionId, Guid productoId);
}
