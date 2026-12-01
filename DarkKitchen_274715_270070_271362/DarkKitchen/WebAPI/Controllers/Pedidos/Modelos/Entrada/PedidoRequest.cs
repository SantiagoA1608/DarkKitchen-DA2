using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Pedidos.Modelos.Entrada;

public class PedidoRequest
{
    public Guid? ClienteId { get; set; }
    public List<ItemsPedido>? ListaItems { get; set; }
    public string? Direccion { get; set; }
    public Guid? TipoEntregaId { get; set; }

    public Pedido ToEntity()
    {
        return new Pedido
        {
            ClienteId = ClienteId,
            ListaItems = ListaItems,
            Direccion = Direccion,
            TipoEntregaId = TipoEntregaId,
            FechaPedido = DateTime.Now,
            Estado = EstadoPedido.Pendiente
        };
    }
}
