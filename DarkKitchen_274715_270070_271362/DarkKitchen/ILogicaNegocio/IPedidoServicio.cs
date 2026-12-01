using Dominio;
using Dominio.Enums;
using ILogicaNegocio.Modelos;

namespace ILogicaNegocio;

public interface IPedidoServicio
{
    Pedido CrearPedido(Pedido pedido);
    Pedido ConsultarPedidoAsAdmin(Guid pedidoId);
    List<Pedido> ConsultaPedidosComoCliente(DateTime fechaComienzo, DateTime fechaHasta, Guid clienteID);
    void EliminarPedido(Guid pedidoId);
    void ActualizarAPreparado(Guid idPedido);
    void CancelarPedido(Guid pedidoId);
    void ActualizarAEnCamino(Guid idPedido);
    void EntregarPedido(Guid idPedido);
    int CalcularPrecioTotalConPromocionesEIVA(Guid idPedido);
    Pedido ObtenerPedido(Guid pedidoId);
    IEnumerable<ProductoMasVendidoDto> ObtenerTop5ProductosMasVendidos(DateTime fechaDesde, DateTime fechaHasta);
    ReporteVentasDto ObtenerReporteVentas(DateTime? fechaDesde, DateTime? fechaHasta);
    List<Pedido> ConsultaPedidosPorEstado(DateTime fechaDesde, DateTime fechaHasta, string? direccion, EstadoPedido? estado);
    void MarcarNoEntregado(Guid idPedido);
    void MarcarDemorado(Guid idPedido);
}
