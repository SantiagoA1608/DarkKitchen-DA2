using DataAccess.Contexto;
using Dominio;
using Dominio.Enums;
using IDataAccess;
using IDataAccess.Modelos;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class PedidoRepositorio(AppDbContext context) : Repositorio<Pedido>(context), IPedidoRepositorio
{
    public override Pedido? Obtener(Guid id)
    {
        return Contexto.Pedidos
            .Include(p => p.TipoEntrega)
            .Include(p => p.ListaItems!).ThenInclude(i => i.Producto)
            .FirstOrDefault(p => p.Id == id);
    }

    public override void Modificar(Pedido pedidoActualizado)
    {
        var pedidoExistente = Contexto.Pedidos.Find(pedidoActualizado.Id);
        if(pedidoExistente == null)
        {
            return;
        }

        Contexto.Entry(pedidoExistente).CurrentValues.SetValues(pedidoActualizado);
        pedidoExistente.TipoEntregaId = pedidoActualizado.TipoEntrega?.Id;
        Contexto.SaveChanges();
    }

    public List<Pedido> ObtenerTodosPedidosComoCliente(Guid id)
    {
        return Contexto.Pedidos.Where(p => p.ClienteId == id).ToList();
    }

    public IEnumerable<ProductoMasVendidoResumen> ObtenerTop5ProductosMasVendidos(DateTime fechaDesde, DateTime fechaHasta)
    {
        return Contexto.Pedidos
            .Where(p => p.Estado == EstadoPedido.Entregado)
            .Where(p => p.FechaPedido >= fechaDesde && p.FechaPedido <= fechaHasta)
            .Include(p => p.ListaItems!)
            .ThenInclude(item => item.Producto)
            .AsEnumerable()
            .SelectMany(p => p.ListaItems ?? [])
            .Where(item => item.Producto != null && item.Cantidad.HasValue)
            .GroupBy(item => item.ProductoId)
            .Select(grupo =>
            {
                var producto = grupo.First().Producto!;
                return new ProductoMasVendidoResumen
                {
                    Codigo = producto.Codigo,
                    Nombre = producto.Nombre,
                    Cantidad = grupo.Sum(item => item.Cantidad!.Value),
                    LinksImagenes = producto.LinksImagenes
                };
            })
            .OrderByDescending(producto => producto.Cantidad)
            .ThenBy(producto => producto.Nombre)
            .Take(5)
            .ToList();
    }
}
