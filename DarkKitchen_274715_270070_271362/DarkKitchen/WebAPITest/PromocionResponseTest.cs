using Dominio;
using WebAPI.Controllers.Promociones.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class PromocionResponseTests
{
    [TestMethod]
    public void Constructor_MapeaCorrectamente()
    {
        var producto = new Producto { Id = Guid.NewGuid(), Codigo = "P001", Nombre = "Pizza" };
        var promocion = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Black Friday",
            FechaDesde = new DateTime(2026, 1, 1),
            FechaHasta = new DateTime(2026, 1, 31),
            PorcentajeDescuento = 10,
            Productos = [producto]
        };

        var response = new PromocionResponse(promocion);

        Assert.AreEqual(promocion.Id, response.Id);
        Assert.AreEqual(promocion.Nombre, response.Nombre);
        Assert.AreEqual(promocion.FechaDesde, response.FechaDesde);
        Assert.AreEqual(promocion.FechaHasta, response.FechaHasta);
        Assert.AreEqual(promocion.PorcentajeDescuento, response.PorcentajeDescuento);
        Assert.AreEqual(1, response.Productos.Count);
        Assert.AreEqual(producto.Id, response.Productos.First().Id);
        Assert.AreEqual(producto.Codigo, response.Productos.First().Codigo);
        Assert.AreEqual(producto.Nombre, response.Productos.First().Nombre);
    }

    [TestMethod]
    public void Constructor_SinProductos_DevuelveListaVacia()
    {
        var promocion = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Promo",
            FechaDesde = new DateTime(2026, 1, 1),
            FechaHasta = new DateTime(2026, 1, 31),
            PorcentajeDescuento = 5,
            Productos = []
        };

        var response = new PromocionResponse(promocion);

        Assert.AreEqual(0, response.Productos.Count);
    }
}
