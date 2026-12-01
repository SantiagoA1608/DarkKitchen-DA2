using Dominio;
using Dominio.Excepciones;

[TestClass]
public class ItemsPedidoTest
{
    [TestMethod]
    public void Validar_ItemValido_NoLanzaExcepcion()
    {
        var item = new ItemsPedido
        {
            Producto = new Producto { Nombre = "Pizza" },
            Cantidad = 2
        };

        item.Validar();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void Validar_CantidadNegativa_LanzaExcepcion()
    {
        var item = new ItemsPedido
        {
            Producto = new Producto { Nombre = "Pizza" },
            Cantidad = -5
        };

        item.Validar();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void Validar_CantidadCero_LanzaExcepcion()
    {
        var item = new ItemsPedido
        {
            Producto = new Producto { Nombre = "Pizza" },
            Cantidad = 0
        };

        item.Validar();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void Validar_ProductoNull_LanzaExcepcion()
    {
        var item = new ItemsPedido
        {
            Producto = null,
            Cantidad = 1
        };

        item.Validar();
    }

    [TestMethod]
    public void Id_GetSet_FuncionaCorrectamente()
    {
        var item = new ItemsPedido();
        var idEsperado = Guid.NewGuid();

        item.Id = idEsperado;
        var idObtenido = item.Id;

        Assert.AreEqual(idEsperado, idObtenido);
    }

    [TestMethod]
    public void PedidoId_GetSet_FuncionaCorrectamente()
    {
        var item = new ItemsPedido();
        var pedidoIdEsperado = Guid.NewGuid();

        item.PedidoId = pedidoIdEsperado;
        var pedidoIdObtenido = item.PedidoId;

        Assert.AreEqual(pedidoIdEsperado, pedidoIdObtenido);
    }

    [TestMethod]
    public void ProductoId_GetSet_FuncionaCorrectamente()
    {
        var item = new ItemsPedido();
        var productoIdEsperado = Guid.NewGuid();

        item.ProductoId = productoIdEsperado;
        var productoIdObtenido = item.ProductoId;

        Assert.AreEqual(productoIdEsperado, productoIdObtenido);
    }

    [TestMethod]
    public void Producto_GetSet_FuncionaCorrectamente()
    {
        var item = new ItemsPedido();
        var productoEsperado = new Producto { Nombre = "Test" };

        item.Producto = productoEsperado;
        var productoObtenido = item.Producto;

        Assert.AreEqual(productoEsperado, productoObtenido);
    }

    [TestMethod]
    public void Cantidad_GetSet_FuncionaCorrectamente()
    {
        var item = new ItemsPedido();
        int? cantidadEsperada = 5;

        item.Cantidad = cantidadEsperada;
        var cantidadObtenida = item.Cantidad;

        Assert.AreEqual(cantidadEsperada, cantidadObtenida);
    }
}
