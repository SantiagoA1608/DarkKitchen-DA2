using Dominio;

namespace IDataAccess;

public interface IUsuarioRepositorio : IRepositorio<Usuario>
{
    Usuario? ObtenerPorEmail(string email);
    IEnumerable<Usuario> Buscar(string? nombre, string? apellido);
}
