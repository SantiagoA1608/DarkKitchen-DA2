using Dominio;
using IDataAccess.Modelos;

namespace IDataAccess;

public interface IPedidoRepositorio : IRepositorio<Pedido>
{
    List<Pedido> ObtenerTodosPedidosComoCliente(Guid id);
    IEnumerable<ProductoMasVendidoResumen> ObtenerTop5ProductosMasVendidos(DateTime fechaDesde, DateTime fechaHasta);
}
