using Dominio;
using Dominio.Enums;

namespace ILogicaNegocio;

public interface ILogicaSesion
{
    Sesion CrearSesion(string email, string contrasena);
    (bool Exito, Sesion? Sesion) Autenticar(string token);
    (bool Exito, Usuario Usuario) Autorizar(Sesion sesion, RolUsuario[] rolesRequeridos);
}
