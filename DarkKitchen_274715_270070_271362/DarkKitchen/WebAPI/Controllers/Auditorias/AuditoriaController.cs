using Dominio.Enums;
using IDataAccess;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Auditorias.Modelos.Salida;
using WebAPI.Filters;

namespace WebAPI.Controllers.Auditorias;

[ApiController]
[Route("api/[controller]")]
public class AuditoriaController(IAuditoriaRepositorio repositorio) : ControllerBase
{
    private readonly IAuditoriaRepositorio _repositorio = repositorio;

    [HttpGet]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult ObtenerPorFiltros(
        [FromQuery] DateTime fechaDesde,
        [FromQuery] DateTime fechaHasta,
        [FromQuery] string nombreEntidad,
        [FromQuery] Guid? idEntidad)
    {
        if(fechaDesde >= fechaHasta)
        {
            return BadRequest(new { mensaje = "La fecha desde debe ser menor que la fecha hasta." });
        }

        var registros = _repositorio.ObtenerPorFiltros(fechaDesde, fechaHasta, nombreEntidad, idEntidad);
        return Ok(registros.Select(r => new RegistroAuditoriaResponse(r)));
    }
}
