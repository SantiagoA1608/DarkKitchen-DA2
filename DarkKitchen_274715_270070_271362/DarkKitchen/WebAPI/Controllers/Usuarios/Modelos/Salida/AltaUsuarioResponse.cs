using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Usuarios.Modelos.Salida;

public class AltaUsuarioResponse(Usuario usuario)
{
    public string Id { get; set; } = usuario.Id.ToString();
    public string Nombre { get; set; } = usuario.Nombre;
    public string Apellido { get; set; } = usuario.Apellido;
    public string Email { get; set; } = usuario.Email;
    public string Telefono { get; set; } = usuario.Telefono;
    public RolUsuario Rol { get; set; } = usuario.Rol;
}
