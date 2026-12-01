using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Usuarios.Modelos.Entrada;
using WebAPI.Controllers.Usuarios.Modelos.Salida;
using WebAPI.Filters;

namespace WebAPI.Controllers.Usuarios;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController(ILogicaUsuario logicaUsuario) : ControllerBase
{
    private readonly ILogicaUsuario _logicaUsuario = logicaUsuario;

    [HttpPost]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public ActionResult<AltaUsuarioResponse> AltaUsuario(AltaUsuarioRequest usuarioRequest)
    {
        var entidad = usuarioRequest.ToEntity();
        var creado = _logicaUsuario.CrearUsuario(entidad);
        return CreatedAtAction(nameof(ObtenerUsuario), new { id = creado.Id }, new AltaUsuarioResponse(creado));
    }

    [HttpGet]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public ActionResult<ObtenerUsuariosResponse> ObtenerUsuarios(
        [FromQuery] string? nombre,
        [FromQuery] string? apellido)
    {
        var usuarios = string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(apellido)
            ? _logicaUsuario.ObtenerTodosUsuarios()
            : _logicaUsuario.BuscarUsuarios(nombre, apellido);
        return Ok(new ObtenerUsuariosResponse(usuarios));
    }

    [HttpGet("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public ActionResult<UsuarioDto> ObtenerUsuario(Guid id)
    {
        var usuario = _logicaUsuario.ObtenerUsuario(id);
        return Ok(new UsuarioDto(usuario));
    }

    [HttpPut("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public ActionResult ModificarUsuario(Guid id, ModificarUsuarioRequest usuarioRequest)
    {
        var usuarioAutenticado = (Dominio.Usuario)HttpContext.Items["usuario"]!;
        if(usuarioAutenticado.Id == id)
        {
            return BadRequest(new { mensaje = "Un usuario no puede modificarse a sí mismo" });
        }

        var entidad = usuarioRequest.ToEntity(id);
        _logicaUsuario.ModificarUsuario(entidad);
        return Ok();
    }

    [HttpDelete("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public ActionResult EliminarUsuario(Guid id)
    {
        var usuarioAutenticado = (Dominio.Usuario)HttpContext.Items["usuario"]!;
        if(usuarioAutenticado.Id == id)
        {
            return BadRequest(new { mensaje = "Un usuario no puede eliminarse a sí mismo" });
        }

        _logicaUsuario.EliminarUsuario(id);
        return Ok();
    }

    [HttpPost("registro")]
    public ActionResult<RegistroResponse> Registro(RegistroRequest visitanteRequest)
    {
        var entidad = visitanteRequest.ToEntity();
        _logicaUsuario.RegistrarUsuario(entidad);
        return CreatedAtAction(nameof(ObtenerUsuario), new { id = entidad.Id }, new RegistroResponse(entidad));
    }
}
