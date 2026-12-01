using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Usuarios.Modelos.Entrada;

public class AltaUsuarioRequest
{
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public required string Email { get; set; }
    public required string Telefono { get; set; }
    public required string Contrasena { get; set; }
    public required RolUsuario Rol { get; set; }

    public Usuario ToEntity()
    {
        return new Usuario { Nombre = Nombre, Apellido = Apellido, Email = Email, Telefono = Telefono, Contrasena = Contrasena, Rol = Rol };
    }
}
