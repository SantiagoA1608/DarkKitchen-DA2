using Dominio;
using Dominio.Enums;
using IDataAccess;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;

namespace LogicaNegocio;

public class LogicaSesion(ILogicaUsuario logicaUsuario, ISesionRepositorio sesionRepositorio) : ILogicaSesion
{
    private readonly ISesionRepositorio _sesionRepositorio = sesionRepositorio;
    private readonly ILogicaUsuario _logicaUsuario = logicaUsuario;

    public Sesion CrearSesion(string email, string contrasena)
    {
        var usuarios = _logicaUsuario.ObtenerTodosUsuarios();
        var usuarioConCredenciales = usuarios.FirstOrDefault(u => u.Email == email && u.Contrasena == contrasena);
        if(usuarioConCredenciales == null)
        {
            throw new ExcepcionCredencialesInvalidas("Credenciales invalidas");
        }

        var sesion = new Sesion { UsuarioId = usuarioConCredenciales.Id, Token = Guid.NewGuid().ToString() };
        _sesionRepositorio.Agregar(sesion);
        return sesion;
    }

    public (bool Exito, Sesion? Sesion) Autenticar(string token)
    {
        var sesiones = _sesionRepositorio.ObtenerTodas();
        var session = sesiones.FirstOrDefault(s => s.Token == token);
        if(session == null)
        {
            return (Exito: false, Sesion: null);
        }

        return (Exito: true, Sesion: session);
    }

    public (bool Exito, Usuario Usuario) Autorizar(Sesion sesion, RolUsuario[] rolesRequeridos)
    {
        var usuario = _logicaUsuario.ObtenerUsuario(sesion.UsuarioId);
        var tieneRol = rolesRequeridos.Contains(usuario.Rol);
        if(!tieneRol)
        {
            return (Exito: false, Usuario: usuario);
        }

        return (Exito: true, Usuario: usuario);
    }
}
