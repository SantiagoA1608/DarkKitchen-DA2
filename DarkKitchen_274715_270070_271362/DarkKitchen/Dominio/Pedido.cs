using System.Text.RegularExpressions;
using Dominio.Enums;
using Dominio.Excepciones;

namespace Dominio;

public class Pedido
{
    public Guid Id { get; set; }
    public List<ItemsPedido>? ListaItems { get; set; }
    public string? Direccion { get; set; }
    public Guid? ClienteId { get; set; }
    public DateTime? FechaPedido { get; set; }
    public DateTime? FechaUltimoCambioEstado { get; set; }
    public int PrecioTotal { get; set; }
    public EstadoPedido Estado { get; set; }
    public Guid? TipoEntregaId { get; set; }
    public TipoEntrega? TipoEntrega { get; set; }
    public List<Promocion>? ListaPromocionesAplicadas { get; set; }
    public void ValidarDireccion()
    {
        var patron = @"^[A-Za-zÁÉÍÓÚáéíóúñÑ.\s]+ \d+( (\d+|apto\s?\d+))?$";
        if(Direccion != null && !Regex.IsMatch(Direccion, patron, RegexOptions.IgnoreCase))
        {
            throw new ExcepcionPedidoInvalido("Direccion invalida");
        }
    }

    public void ValidarListaItems()
    {
        if(ListaItems == null)
        {
            throw new ExcepcionPedidoInvalido("El pedido tiene que tener una lista de productos");
        }
    }

    public void ValidarCliente()
    {
        if(ClienteId == null)
        {
            throw new ExcepcionPedidoInvalido("El pedido tiene que tener un cliente");
        }
    }

    public void ValidarFechaPedido()
    {
        if(FechaPedido < DateTime.Now.AddMinutes(-1))
        {
            throw new ExcepcionPedidoInvalido("Fecha de pedido invalido");
        }
    }

    public int CalcularPrecio()
    {
        if(ListaItems != null)
        {
            PrecioTotal = ListaItems.Where(item => item.Producto != null && item.Cantidad.HasValue)
                .Sum(item => item.Producto.Precio * item.Cantidad.Value);
        }

        return (int)PrecioTotal;
    }

    public void ValidarEstado()
    {
        if(!Enum.IsDefined(typeof(EstadoPedido), Estado))
        {
            throw new ExcepcionPedidoInvalido("El estado del pedido no es válido.");
        }
    }

    public void ValidarTipoEntrega()
    {
    }

    public void ValidarListaPromociones()
    {
        if(ListaPromocionesAplicadas == null)
        {
            throw new ExcepcionPedidoInvalido("Debe tener lista de promociones al crearse");
        }
    }

    public void ValidarTodo()
    {
        ValidarDireccion();
        ValidarListaItems();
        ValidarCliente();
        ValidarFechaPedido();
        ValidarEstado();
        ValidarTipoEntrega();
        CalcularPrecio();
    }
}
