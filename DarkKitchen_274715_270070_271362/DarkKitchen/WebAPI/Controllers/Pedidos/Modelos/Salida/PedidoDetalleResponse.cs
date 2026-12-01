using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Pedidos.Modelos.Salida;

public class PedidoDetalleResponse(Pedido pedido)
{
    public Guid Id { get; set; } = pedido.Id;
    public Guid? ClienteId { get; set; } = pedido.ClienteId;
    public DateTime? Fecha { get; set; } = pedido.FechaPedido;
    public EstadoPedido Estado { get; set; } = pedido.Estado;
    public string? Direccion { get; set; } = pedido.Direccion;
    public int MontoTotal { get; set; } = pedido.PrecioTotal;
    public string? TipoEntrega { get; set; } = pedido.TipoEntrega?.Nombre;
    public int CostoEnvio { get; set; } = pedido.TipoEntrega?.Precio ?? 0;
    public List<ItemPedidoResponse> Productos { get; set; } =
        pedido.ListaItems?.Select(i => new ItemPedidoResponse(i)).ToList() ?? [];
}

public class ItemPedidoResponse(ItemsPedido item)
{
    public Guid ProductoId { get; set; } = item.ProductoId;
    public string? Codigo { get; set; } = item.Producto?.Codigo;
    public string? Nombre { get; set; } = item.Producto?.Nombre;
    public int Precio { get; set; } = item.Producto?.Precio ?? 0;
    public int Cantidad { get; set; } = item.Cantidad ?? 0;
}
