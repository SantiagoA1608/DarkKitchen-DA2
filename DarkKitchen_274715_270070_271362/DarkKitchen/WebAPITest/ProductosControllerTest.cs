using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using ILogicaNegocio;
using ILogicaNegocio.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

using WebAPI.Controllers.Productos;
using WebAPI.Controllers.Productos.Modelos.Entrada;
using WebAPI.Controllers.Productos.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class ProductosControllerTests
{
    private Mock<IProductoServicio> _servicioMock = null!;
    private Mock<IPedidoServicio> _pedidoServicioMock = null!;
    private Mock<IImportadorManager> _importadorManagerMock = null!;
    private ProductosController _controller = null!;
    private Producto _producto = null!;

    [TestInitialize]
    public void Setup()
    {
        _servicioMock = new Mock<IProductoServicio>();
        _pedidoServicioMock = new Mock<IPedidoServicio>();
        _importadorManagerMock = new Mock<IImportadorManager>();
        _controller = new ProductosController(
            _servicioMock.Object,
            _pedidoServicioMock.Object,
            _importadorManagerMock.Object);
        _producto = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Milanesa napolitana",
            Codigo = "PROD01",
            Descripcion = "Milanesa napolitana con salsa y queso derretido",
            Precio = 500,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["imagen1.jpg"],
            EstadoActivo = true
        };
        var usuario = new Usuario { Email = "admin@test.com" };
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["usuario"] = usuario;
    }

    [TestMethod]
    public void Agregar_ProductoValido_Retorna201()
    {
        var request = new ProductoRequest
        {
            Nombre = "Milanesa napolitana",
            Codigo = "PROD01",
            Descripcion = "Milanesa napolitana con salsa y queso derretido",
            Precio = 500,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["imagen1.jpg"],
            EstadoActivo = true
        };
        _servicioMock.Setup(s => s.Agregar(It.IsAny<Producto>(), "admin@test.com")).Returns(_producto);

        var resultado = _controller.Agregar(request);

        Assert.IsInstanceOfType(resultado, typeof(CreatedAtActionResult));
        var createdResult = resultado as CreatedAtActionResult;
        Assert.IsInstanceOfType(createdResult!.Value, typeof(ProductoResponse));
    }

    [TestMethod]
    public void Agregar_ProductoInvalido_Retorna400()
    {
        var request = new ProductoRequest { Nombre = "Corto" };
        _servicioMock.Setup(s => s.Agregar(It.IsAny<Producto>(), "admin@test.com"))
            .Throws(new ExcepcionProductoInvalido("El nombre debe tener al menos 10 caracteres"));

        var resultado = _controller.Agregar(request);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void Obtener_ProductoExistente_Retorna200()
    {
        _servicioMock.Setup(s => s.Obtener(_producto.Id)).Returns(_producto);

        var resultado = _controller.Obtener(_producto.Id);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        Assert.IsInstanceOfType(okResult!.Value, typeof(ProductoResponse));
    }

    [TestMethod]
    public void Obtener_ProductoInexistente_Retorna404()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.Obtener(id))
            .Throws(new ExcepcionProductoNoEncontrado(id));

        var resultado = _controller.Obtener(id);

        Assert.IsInstanceOfType(resultado, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public void ObtenerProductos_Activos_Retorna200ConLista()
    {
        var lista = new List<Producto> { _producto };
        _servicioMock.Setup(s => s.ObtenerPorFiltros(null, null, null)).Returns(lista);

        var resultado = _controller.ObtenerProductos(null, null, null, activo: true);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<ProductoResponse>;
        Assert.AreEqual(1, response!.Count());
    }

    [TestMethod]
    public void ObtenerProductos_Activos_ListaVacia_Retorna200ConListaVacia()
    {
        _servicioMock.Setup(s => s.ObtenerPorFiltros(null, null, null)).Returns([]);

        var resultado = _controller.ObtenerProductos(null, null, null, activo: true);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<ProductoResponse>;
        Assert.IsFalse(response!.Any());
    }

    [TestMethod]
    public void ObtenerProductos_ConFiltros_Retorna200ConLista()
    {
        var lista = new List<Producto> { _producto };
        _servicioMock.Setup(s => s.ObtenerPorFiltros("Minutas clasicas", CategoriaProducto.Pastas, "Milanesa"))
            .Returns(lista);

        var resultado = _controller.ObtenerProductos("Minutas clasicas", CategoriaProducto.Pastas, "Milanesa", null);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<ProductoResponse>;
        Assert.AreEqual(1, response!.Count());
    }

    [TestMethod]
    public void ObtenerProductos_ListaVacia_Retorna200ConListaVacia()
    {
        _servicioMock.Setup(s => s.ObtenerPorFiltros(null, null, null)).Returns([]);

        var resultado = _controller.ObtenerProductos(null, null, null, null);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<ProductoResponse>;
        Assert.IsFalse(response!.Any());
    }

    [TestMethod]
    public void ObtenerMasVendidos_Retorna200ConLista()
    {
        var fechaDesde = DateTime.Today.AddDays(-7);
        var fechaHasta = DateTime.Today;
        var ranking = new List<ProductoMasVendidoDto>
        {
            new()
            {
                Codigo = _producto.Codigo,
                Nombre = _producto.Nombre,
                Cantidad = 4,
                LinksImagenes = _producto.LinksImagenes
            }
        };

        _pedidoServicioMock
            .Setup(s => s.ObtenerTop5ProductosMasVendidos(fechaDesde, fechaHasta))
            .Returns(ranking);

        var resultado = _controller.ObtenerMasVendidos(fechaDesde, fechaHasta);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<ProductoMasVendidoResponse>;
        Assert.IsNotNull(response);
        Assert.AreEqual(1, response!.Count());
        var primero = response.FirstOrDefault();
        Assert.IsNotNull(primero);
        Assert.AreEqual(4, primero!.Cantidad);
    }

    [TestMethod]
    public void Modificar_ProductoValido_Retorna200()
    {
        var request = new ProductoRequest { Nombre = "Milanesa napolitana" };
        _servicioMock.Setup(s => s.Modificar(It.IsAny<Producto>(), "admin@test.com"));

        var resultado = _controller.Modificar(_producto.Id, request);

        Assert.IsInstanceOfType(resultado, typeof(OkResult));
        _servicioMock.Verify(s => s.Modificar(It.IsAny<Producto>(), "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void Modificar_ProductoInexistente_Retorna404()
    {
        var id = Guid.NewGuid();
        var request = new ProductoRequest { Nombre = "Milanesa napolitana" };
        _servicioMock.Setup(s => s.Modificar(It.IsAny<Producto>(), "admin@test.com"))
            .Throws(new ExcepcionProductoNoEncontrado(id));

        var resultado = _controller.Modificar(id, request);

        Assert.IsInstanceOfType(resultado, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public void Modificar_DatosInvalidos_Retorna400()
    {
        var id = Guid.NewGuid();
        var request = new ProductoRequest { Nombre = "Corto" };
        _servicioMock.Setup(s => s.Modificar(It.IsAny<Producto>(), "admin@test.com"))
            .Throws(new ExcepcionProductoInvalido("El nombre debe tener al menos 10 caracteres"));

        var resultado = _controller.Modificar(id, request);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void ObtenerImportadores_Retorna200YLista()
    {
        var lista = new List<ImportadorDisponibleDto>
        {
            new ImportadorDisponibleDto { Nombre = "Test", Descripcion = "Desc" }
        };
        _importadorManagerMock.Setup(m => m.ObtenerImportadoresDisponibles()).Returns(lista);

        var resultado = _controller.ObtenerImportadores();

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        Assert.AreEqual(lista, okResult!.Value);
    }

    [TestMethod]
    public void Importar_ArchivoValido_Retorna200YProductos()
    {
        var fileMock = new Mock<IFormFile>();
        var content = "dummy";
        var ms = new MemoryStream();
        var writer = new StreamWriter(ms);
        writer.Write(content);
        writer.Flush();
        ms.Position = 0;

        fileMock.Setup(_ => _.OpenReadStream()).Returns(ms);
        fileMock.Setup(_ => _.Length).Returns(ms.Length);

        var productos = new List<Producto> { _producto };
        _servicioMock
            .Setup(s => s.ImportarProductos("TestImporter", It.IsAny<Stream>(), "admin@test.com"))
            .Returns(productos);

        var resultado = _controller.Importar("TestImporter", fileMock.Object);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<ProductoResponse>;
        Assert.IsNotNull(response);
        Assert.AreEqual(1, response!.Count());
        Assert.AreEqual(_producto.Codigo, response.First().Codigo);
    }

    [TestMethod]
    public void Importar_ArchivoNulo_Retorna400()
    {
        var resultado = _controller.Importar("TestImporter", null!);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void Importar_ArchivoVacio_Retorna400()
    {
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(_ => _.Length).Returns(0);

        var resultado = _controller.Importar("TestImporter", fileMock.Object);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }
}
