using Dominio.Excepciones;

namespace Dominio;

public class ItemsPedido
{
    public Guid Id { get; set; }
    public Guid PedidoId { get; set; }
    public Guid ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public int? Cantidad { get; set; }

    public void Validar()
    {
        if(Producto == null)
        {
            throw new ExcepcionPedidoInvalido("Producto no puede ser null");
        }

        if(Cantidad <= 0)
        {
            throw new ExcepcionPedidoInvalido("Cantidad inválida");
        }
    }
}
