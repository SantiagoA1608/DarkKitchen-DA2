using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Pedidos.Modelos.Entrada;
using WebAPI.Controllers.Pedidos.Modelos.Salida;
using WebAPI.Filters;

namespace WebAPI.Controllers.Pedidos;

[ApiController]
[Route("api/[controller]")]
public class PedidosController(IPedidoServicio servicio) : ControllerBase
{
    private readonly IPedidoServicio _servicio = servicio;

    [HttpPost]
    [AutorizationFilter(RolUsuario.Cliente)]
    public IActionResult CrearPedido([FromBody] PedidoRequest request)
    {
        var creado = _servicio.CrearPedido(request.ToEntity());
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, new PedidoResponse(creado));
    }

    [HttpGet("{id}")]
    [AutorizationFilter(RolUsuario.Cliente, RolUsuario.Preparador, RolUsuario.Administrativo)]
    public IActionResult Obtener(Guid id)
    {
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new PedidoDetalleResponse(pedido));
    }

    [HttpGet("/api/clientes/{clienteId}/pedidos")]
    [AutorizationFilter(RolUsuario.Cliente)]
    public IActionResult ConsultarMisPedidos(
        Guid clienteId,
        [FromQuery] DateTime fechaDesde,
        [FromQuery] DateTime fechaHasta,
        [FromQuery] EstadoPedido? estado)
    {
        var pedidos = _servicio.ConsultaPedidosComoCliente(fechaDesde, fechaHasta, clienteId);
        if(estado.HasValue)
        {
            pedidos = pedidos.Where(p => p.Estado == estado.Value).ToList();
        }

        return Ok(pedidos.Select(p => new PedidoResumenResponse(p)).ToList());
    }

    [HttpGet("preparador")]
    [AutorizationFilter(RolUsuario.Preparador, RolUsuario.Administrativo)]
    public IActionResult ConsultarPorEstado(
        [FromQuery] DateTime fechaDesde,
        [FromQuery] DateTime fechaHasta,
        [FromQuery] string? direccion,
        [FromQuery] EstadoPedido? estado)
    {
        var pedidos = _servicio.ConsultaPedidosPorEstado(fechaDesde, fechaHasta, direccion, estado);
        return Ok(pedidos.Select(p => new PedidoDetalleResponse(p)).ToList());
    }

    [HttpPatch("{id}/preparado")]
    [AutorizationFilter(RolUsuario.Preparador, RolUsuario.Administrativo)]
    public IActionResult MarcarPreparado(Guid id)
    {
        _servicio.ActualizarAPreparado(id);
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new CambioEstadoResponse(pedido));
    }

    [HttpPatch("{id}/cancelado")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Cancelar(Guid id)
    {
        _servicio.CancelarPedido(id);
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new CambioEstadoResponse(pedido));
    }

    [HttpPatch("{id}/en-camino")]
    [AutorizationFilter(RolUsuario.Preparador)]
    public IActionResult MarcarEnCamino(Guid id)
    {
        _servicio.ActualizarAEnCamino(id);
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new CambioEstadoResponse(pedido));
    }

    [HttpPatch("{id}/entregado")]
    [AutorizationFilter(RolUsuario.Preparador)]
    public IActionResult Entregar(Guid id)
    {
        _servicio.EntregarPedido(id);
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new CambioEstadoResponse(pedido));
    }

    [HttpPatch("{id}/no-entregado")]
    [AutorizationFilter(RolUsuario.Preparador)]
    public IActionResult MarcarNoEntregado(Guid id)
    {
        _servicio.MarcarNoEntregado(id);
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new CambioEstadoResponse(pedido));
    }

    [HttpGet("/reportes/ventas")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult ObtenerReporteVentas([FromQuery] DateTime? fechaDesde, [FromQuery] DateTime? fechaHasta)
    {
        var reporte = _servicio.ObtenerReporteVentas(fechaDesde, fechaHasta);
        return Ok(reporte);
    }

    [HttpPatch("{id}/demorado")]
    [AutorizationFilter(RolUsuario.Preparador, RolUsuario.Administrativo)]
    public IActionResult MarcarDemorado(Guid id)
    {
        _servicio.MarcarDemorado(id);
        var pedido = _servicio.ObtenerPedido(id);
        return Ok(new CambioEstadoResponse(pedido));
    }
}
