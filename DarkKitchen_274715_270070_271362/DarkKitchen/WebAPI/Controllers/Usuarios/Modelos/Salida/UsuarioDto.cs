using Dominio;

namespace WebAPI.Controllers.Usuarios.Modelos.Salida;

public class UsuarioDto(Usuario usuario)
{
    public string? Id { get; set; } = usuario.Id.ToString();
    public string? Nombre { get; set; } = usuario.Nombre;
    public string? Apellido { get; set; } = usuario.Apellido;
    public string? Email { get; set; } = usuario.Email;
    public string? Telefono { get; set; } = usuario.Telefono;
    public string Rol { get; set; } = usuario.Rol.ToString();
}
