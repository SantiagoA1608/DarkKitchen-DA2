using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Sesiones.Modelos.Entrada;
using WebAPI.Controllers.Sesiones.Modelos.Salida;

namespace WebAPI.Controllers.Sesiones;

[ApiController]
[Route("api/sesiones")]
public class SesionesController(ILogicaSesion logicaSesion) : ControllerBase
{
    private readonly ILogicaSesion _logicaSesion = logicaSesion;

    [HttpPost]
    public ActionResult<CrearSesionResponse> CrearSesion(CrearSesionRequest crearSesionRequest)
    {
        var sesion = _logicaSesion.CrearSesion(crearSesionRequest.Email, crearSesionRequest.Contrasena);
        return Ok(new CrearSesionResponse(sesion));
    }

    [HttpGet("me")]
    public ActionResult ObtenerUsuarioActual()
    {
        var token = Request.Headers["Authorization"].ToString();
        if(string.IsNullOrWhiteSpace(token))
        {
            return Unauthorized();
        }

        var (authExitoso, sesion) = _logicaSesion.Autenticar(token);
        if(!authExitoso)
        {
            return Unauthorized();
        }

        var (_, usuario) = _logicaSesion.Autorizar(sesion!, []);
        return Ok(new { rol = usuario.Rol.ToString(), usuarioId = usuario.Id });
    }
}
