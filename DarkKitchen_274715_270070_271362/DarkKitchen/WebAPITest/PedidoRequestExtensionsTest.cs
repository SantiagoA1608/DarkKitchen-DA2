using Dominio;
using WebAPI.Controllers.Pedidos.Modelos.Entrada;

namespace WebAPITest;

[TestClass]
public class PedidoRequestExtensionsTests
{
    [TestMethod]
    public void AEntidad_MapeaCorrectamente()
    {
        var clienteId = Guid.NewGuid();
        var items = new List<ItemsPedido> { new ItemsPedido { Cantidad = 1 } };
        var tipoEntregaId = Guid.NewGuid();
        var request = new PedidoRequest
        {
            ClienteId = clienteId,
            ListaItems = items,
            Direccion = "Av Italia 1234 apto 5",
            TipoEntregaId = tipoEntregaId
        };

        var entidad = request.AEntidad();

        Assert.AreEqual(clienteId, entidad.ClienteId);
        Assert.AreSame(items, entidad.ListaItems);
        Assert.AreEqual("Av Italia 1234 apto 5", entidad.Direccion);
        Assert.AreEqual(request.TipoEntregaId, entidad.TipoEntregaId);
    }

    [TestMethod]
    public void AEntidad_GeneraIdNuevo()
    {
        var request = new PedidoRequest { ClienteId = Guid.NewGuid() };

        var entidad = request.AEntidad();

        Assert.AreNotEqual(Guid.Empty, entidad.Id);
    }

    [TestMethod]
    public void AEntidad_AsignaFechaActual()
    {
        var antes = DateTime.Now.AddSeconds(-1);
        var request = new PedidoRequest { ClienteId = Guid.NewGuid() };

        var entidad = request.AEntidad();

        Assert.IsTrue(entidad.FechaPedido >= antes);
        Assert.IsTrue(entidad.FechaPedido <= DateTime.Now.AddSeconds(1));
    }

    [TestMethod]
    public void AEntidad_TipoEntregaHs24_MapeaCorrectamente()
    {
        var tipoEntregaId = Guid.NewGuid();
        var request = new PedidoRequest
        {
            ClienteId = Guid.NewGuid(),
            TipoEntregaId = tipoEntregaId
        };

        var entidad = request.AEntidad();

        Assert.AreEqual(request.TipoEntregaId, entidad.TipoEntregaId);
    }
}
