using Dominio;

namespace IDataAccess;

public interface ISesionRepositorio
{
    Sesion Agregar(Sesion sesion);
    IEnumerable<Sesion> ObtenerTodas();
}
