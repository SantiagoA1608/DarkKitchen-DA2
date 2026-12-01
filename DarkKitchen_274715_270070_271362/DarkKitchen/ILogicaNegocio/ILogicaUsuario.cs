using Dominio;

namespace ILogicaNegocio;

public interface ILogicaUsuario
{
    Usuario CrearUsuario(Usuario usuario);
    Usuario ObtenerUsuario(Guid id);
    IEnumerable<Usuario> BuscarUsuarios(string? nombre, string? apellido);
    IEnumerable<Usuario> ObtenerTodosUsuarios();
    void ModificarUsuario(Usuario usuarioActualizado);
    void EliminarUsuario(Guid id);
    Usuario RegistrarUsuario(Usuario usuario);
}
