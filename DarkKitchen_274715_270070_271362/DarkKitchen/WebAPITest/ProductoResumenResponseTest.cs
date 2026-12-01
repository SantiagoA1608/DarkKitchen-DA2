using Dominio;
using WebAPI.Controllers.Promociones.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class ProductoResumenResponseTests
{
    [TestMethod]
    public void Constructor_MapeaCorrectamente()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "P001",
            Nombre = "Milanesa napolitana"
        };

        var response = new ProductoResumenResponse(producto);

        Assert.AreEqual(producto.Id, response.Id);
        Assert.AreEqual(producto.Codigo, response.Codigo);
        Assert.AreEqual(producto.Nombre, response.Nombre);
    }

    [TestMethod]
    public void Constructor_CamposNulos_MapeaNull()
    {
        var producto = new Producto { Id = Guid.NewGuid() };

        var response = new ProductoResumenResponse(producto);

        Assert.AreEqual(producto.Id, response.Id);
        Assert.IsNull(response.Codigo);
        Assert.IsNull(response.Nombre);
    }
}
