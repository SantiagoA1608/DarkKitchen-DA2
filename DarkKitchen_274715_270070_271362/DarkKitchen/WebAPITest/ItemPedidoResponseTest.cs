using Dominio;
using WebAPI.Controllers.Pedidos.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class ItemPedidoResponseTests
{
    [TestMethod]
    public void Constructor_ConProducto_MapeaCorrectamente()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "P001",
            Nombre = "Milanesa napolitana",
            Precio = 350
        };
        var item = new ItemsPedido
        {
            ProductoId = producto.Id,
            Producto = producto,
            Cantidad = 2
        };

        var response = new ItemPedidoResponse(item);

        Assert.AreEqual(producto.Id, response.ProductoId);
        Assert.AreEqual("P001", response.Codigo);
        Assert.AreEqual("Milanesa napolitana", response.Nombre);
        Assert.AreEqual(350, response.Precio);
        Assert.AreEqual(2, response.Cantidad);
    }

    [TestMethod]
    public void Constructor_ProductoNull_DevuelvePrecioCeroYNombresNull()
    {
        var item = new ItemsPedido
        {
            ProductoId = Guid.NewGuid(),
            Producto = null,
            Cantidad = 1
        };

        var response = new ItemPedidoResponse(item);

        Assert.IsNull(response.Codigo);
        Assert.IsNull(response.Nombre);
        Assert.AreEqual(0, response.Precio);
        Assert.AreEqual(1, response.Cantidad);
    }

    [TestMethod]
    public void Constructor_CantidadNull_DevuelveCero()
    {
        var item = new ItemsPedido
        {
            ProductoId = Guid.NewGuid(),
            Producto = null,
            Cantidad = null
        };

        var response = new ItemPedidoResponse(item);

        Assert.AreEqual(0, response.Cantidad);
    }
}
