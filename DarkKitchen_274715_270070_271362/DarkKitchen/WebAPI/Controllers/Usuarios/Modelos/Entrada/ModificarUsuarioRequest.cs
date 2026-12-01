using Dominio;

namespace WebAPI.Controllers.Usuarios.Modelos.Entrada;

public class ModificarUsuarioRequest
{
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public required string Email { get; set; }
    public required string Telefono { get; set; }

    public Usuario ToEntity(Guid id)
    {
        return new Usuario
        {
            Id = id,
            Nombre = Nombre,
            Apellido = Apellido,
            Email = Email,
            Telefono = Telefono
        };
    }
}
