using DataAccess.Contexto;
using Dominio;
using IDataAccess;

namespace DataAccess;

public class SesionRepositorio(AppDbContext context) : Repositorio<Sesion>(context), ISesionRepositorio
{
    public IEnumerable<Sesion> ObtenerTodas()
    {
        return ObtenerTodos();
    }
}
