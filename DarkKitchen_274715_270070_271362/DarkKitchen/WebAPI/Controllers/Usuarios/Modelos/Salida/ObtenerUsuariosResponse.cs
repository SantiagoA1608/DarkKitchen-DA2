using Dominio;

namespace WebAPI.Controllers.Usuarios.Modelos.Salida;

public class ObtenerUsuariosResponse(IEnumerable<Usuario> usuarios)
{
    public IEnumerable<UsuarioDto> Usuarios { get; set; } = usuarios.Select(u => new UsuarioDto(u));
}
