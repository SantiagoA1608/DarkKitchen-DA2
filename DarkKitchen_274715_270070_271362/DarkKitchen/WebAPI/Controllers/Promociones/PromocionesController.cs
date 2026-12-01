using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Promociones.Modelos.Entrada;
using WebAPI.Controllers.Promociones.Modelos.Salida;
using WebAPI.Filters;

namespace WebAPI.Controllers.Promociones;

[ApiController]
[Route("api/[controller]")]
public class PromocionesController(IPromocionServicio servicio) : ControllerBase
{
    private readonly IPromocionServicio _servicio = servicio;

    [HttpPost]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Agregar([FromBody] PromocionRequest request)
    {
        try
        {
            var usuario = (Usuario)HttpContext.Items["usuario"]!;
            var creada = _servicio.Agregar(request.ToEntity(), usuario.Email!);
            return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, new PromocionResponse(creada));
        }
        catch(ExcepcionPromocionInvalida ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Obtener(Guid id)
    {
        try
        {
            var promocion = _servicio.Obtener(id);
            return Ok(new PromocionResponse(promocion));
        }
        catch(ExcepcionPromocionNoEncontrada ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    [AutorizationFilter(RolUsuario.Cliente, RolUsuario.Administrativo)]
    public IActionResult ObtenerPromociones([FromQuery] DateTime? fecha)
    {
        if(fecha.HasValue)
        {
            var vigentes = _servicio.ObtenerVigentes(fecha.Value);
            return Ok(vigentes.Select(p => new PromocionResponse(p)));
        }

        var promociones = _servicio.ObtenerTodos();
        return Ok(promociones.Select(p => new PromocionResponse(p)));
    }

    [HttpPut("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Modificar(Guid id, [FromBody] PromocionRequest request)
    {
        try
        {
            var usuario = (Usuario)HttpContext.Items["usuario"]!;
            var promocion = request.ToEntity();
            promocion.Id = id;
            _servicio.Modificar(promocion, usuario.Email!);
            return Ok();
        }
        catch(ExcepcionPromocionNoEncontrada ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch(ExcepcionPromocionInvalida ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPost("{promocionId}/productos")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult AgregarProducto(Guid promocionId, [FromBody] Guid productoId)
    {
        try
        {
            _servicio.AgregarProducto(promocionId, productoId);
            return Ok();
        }
        catch(ExcepcionPromocionNoEncontrada ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch(ExcepcionPromocionInvalida ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{promocionId}/productos/{productoId}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult QuitarProducto(Guid promocionId, Guid productoId)
    {
        try
        {
            _servicio.QuitarProducto(promocionId, productoId);
            return Ok();
        }
        catch(ExcepcionPromocionNoEncontrada ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}
