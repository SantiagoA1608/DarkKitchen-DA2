using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.TipoEntrega.Modelos.Entrada;
using WebAPI.Controllers.TipoEntrega.Modelos.Salida;
using WebAPI.Filters;

namespace WebAPI.Controllers.TipoEntrega;

[ApiController]
[Route("api/tipos-entrega")]
public class TipoEntregaController(ITipoEntregaServicio servicio) : ControllerBase
{
    private readonly ITipoEntregaServicio _servicio = servicio;

    [HttpPost]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult CrearTipoEntrega([FromBody] TipoEntregaRequest request)
    {
        var creado = _servicio.CrearTipoEntrega(request.ToEntity());
        return CreatedAtAction(nameof(CrearTipoEntrega), new { id = creado.Id }, new TipoEntregaResponse(creado));
    }

    [HttpGet("{nombre}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult ObtenerPorNombre(string nombre)
    {
        var tipoEntrega = _servicio.ObtenerTipoEntrega(nombre);
        return Ok(new TipoEntregaResponse(tipoEntrega));
    }

    [HttpPut("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult ModificarTipoEntrega(Guid id, [FromBody] TipoEntregaRequest request)
    {
        var tipoEntrega = request.ToEntity();
        tipoEntrega.Id = id;
        _servicio.ModificarTipoEntrega(tipoEntrega);
        return Ok(new TipoEntregaResponse(tipoEntrega));
    }

    [HttpGet]
    [AutorizationFilter(RolUsuario.Administrativo, RolUsuario.Cliente)]
    public IActionResult ObtenerTodos()
    {
        var tipos = _servicio.ObtenerTodos();
        return Ok(tipos.Select(t => new TipoEntregaResponse(t)));
    }
}
