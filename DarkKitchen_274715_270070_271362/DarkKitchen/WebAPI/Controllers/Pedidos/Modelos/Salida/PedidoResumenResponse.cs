using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Pedidos.Modelos.Salida;

public class PedidoResumenResponse(Pedido pedido)
{
    public Guid Id { get; set; } = pedido.Id;
    public Guid? ClienteId { get; set; } = pedido.ClienteId;
    public DateTime? Fecha { get; set; } = pedido.FechaPedido;
    public EstadoPedido Estado { get; set; } = pedido.Estado;
    public int MontoTotal { get; set; } = pedido.PrecioTotal;
    public int CantidadProductos { get; set; } = pedido.ListaItems?.Count ?? 0;
}
