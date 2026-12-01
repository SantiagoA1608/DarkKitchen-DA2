using Dominio;
using Dominio.Enums;

namespace WebAPI.Controllers.Pedidos.Modelos.Salida;

public class CambioEstadoResponse(Pedido pedido)
{
    public Guid Id { get; set; } = pedido.Id;
    public EstadoPedido Estado { get; set; } = pedido.Estado;
    public DateTime FechaCambio { get; set; } = pedido.FechaUltimoCambioEstado ?? DateTime.Now;
}
