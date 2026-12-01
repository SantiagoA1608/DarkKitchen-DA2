using Dominio;

namespace WebAPI.Controllers.Pedidos.Modelos.Salida;

public class PedidoResponse(Pedido pedido)
{
    public Guid? Id { get; set; } = pedido.Id;
    public Guid? ClienteId { get; set; } = pedido.ClienteId;
    public DateTime? Fecha { get; set; } = pedido.FechaPedido;
    public int TotalPedido { get; set; } = pedido.PrecioTotal;
}
