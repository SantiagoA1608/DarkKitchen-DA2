using Dominio;
using IDataAccess;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;

namespace LogicaNegocio;

public class LogicaUsuario(IUsuarioRepositorio repositorioUsuario) : ILogicaUsuario
{
    private readonly IUsuarioRepositorio _repositorioUsuario = repositorioUsuario;

    public Usuario CrearUsuario(Usuario usuario)
    {
        usuario.ValidarNombre();
        usuario.ValidarApellido();
        usuario.ValidarEmail();
        usuario.ValidarTelefono();
        usuario.ValidarContrasena();

        Usuario? usuarioExistente = _repositorioUsuario.ObtenerPorEmail(usuario.Email!);
        if(usuarioExistente != null)
        {
            throw new ExcepcionObjetoYaExiste("Ya existe un usuario con ese email");
        }

        return _repositorioUsuario.Agregar(usuario);
    }

    public Usuario RegistrarUsuario(Usuario usuario)
    {
        usuario.ValidarNombre();
        usuario.ValidarApellido();
        usuario.ValidarEmail();
        usuario.ValidarTelefono();
        usuario.ValidarContrasena();

        Usuario? usuarioExistente = _repositorioUsuario.ObtenerPorEmail(usuario.Email!);
        if(usuarioExistente != null)
        {
            throw new ExcepcionObjetoYaExiste("Ya existe un usuario con ese email");
        }

        usuario.Rol = Dominio.Enums.RolUsuario.Cliente;
        return _repositorioUsuario.Agregar(usuario);
    }

    public Usuario ObtenerUsuario(Guid id)
    {
        Usuario? usuario = _repositorioUsuario.Obtener(id);
        if(usuario == null)
        {
            throw new ExcepcionObjetoNoEncontrado("No se encontró el usuario");
        }

        return usuario;
    }

    public IEnumerable<Usuario> BuscarUsuarios(string? nombre, string? apellido)
    {
        return _repositorioUsuario.Buscar(nombre, apellido);
    }

    public IEnumerable<Usuario> ObtenerTodosUsuarios()
    {
        return _repositorioUsuario.ObtenerTodos();
    }

    public void ModificarUsuario(Usuario usuarioActualizado)
    {
        Usuario? usuarioExistente = _repositorioUsuario.Obtener(usuarioActualizado.Id);
        if(usuarioExistente == null)
        {
            throw new ExcepcionObjetoNoEncontrado("No se encontró el usuario");
        }

        _repositorioUsuario.Modificar(usuarioActualizado);
    }

    public void EliminarUsuario(Guid id)
    {
        Usuario? usuarioExistente = _repositorioUsuario.Obtener(id);
        if(usuarioExistente == null)
        {
            throw new ExcepcionObjetoNoEncontrado("No se encontró el usuario");
        }

        _repositorioUsuario.Eliminar(id);
    }
}
