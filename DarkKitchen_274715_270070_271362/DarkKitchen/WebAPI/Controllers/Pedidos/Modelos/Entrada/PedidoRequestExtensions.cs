using Dominio;

namespace WebAPI.Controllers.Pedidos.Modelos.Entrada;

public static class PedidoRequestExtensions
{
    public static Pedido AEntidad(this PedidoRequest request)
    {
        return new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = request.ClienteId,
            ListaItems = request.ListaItems,
            Direccion = request.Direccion,
            TipoEntregaId = request.TipoEntregaId,
            FechaPedido = DateTime.Now
        };
    }
}
