using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using IDataAccess;
using ILogicaNegocio;
using LogicaNegocio;
using Moq;

namespace LogicaNegocioTest;

[TestClass]
public class ProductoServicioTests
{
    private Mock<IProductoRepositorio> _repositorioMock = null!;
    private Mock<IAuditoriaRepositorio> _auditoriaRepositorioMock = null!;
    private Mock<IImportadorManager> _importadorManagerMock = null!;
    private ProductoServicio _servicio = null!;
    private Producto _producto = null!;

    [TestInitialize]
    public void Setup()
    {
        _repositorioMock = new Mock<IProductoRepositorio>(MockBehavior.Strict);
        _importadorManagerMock = new Mock<IImportadorManager>(MockBehavior.Strict);
        _auditoriaRepositorioMock = new Mock<IAuditoriaRepositorio>(MockBehavior.Strict);
        _servicio = new ProductoServicio(_repositorioMock.Object, _auditoriaRepositorioMock.Object, _importadorManagerMock.Object);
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
    }

    [TestMethod]
    public void Agregar_ProductoValido_LlamaRepositorio()
    {
        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(_producto.Codigo!))
            .Returns((Producto?)null);
        _repositorioMock
            .Setup(r => r.Agregar(_producto))
            .Returns(_producto);
        _auditoriaRepositorioMock
            .Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        var resultado = _servicio.Agregar(_producto, "admin@test.com");

        Assert.AreEqual(_producto, resultado);
        _repositorioMock.Verify(r => r.Agregar(_producto), Times.Once);
        _repositorioMock.Verify(r => r.ObtenerPorCodigo(_producto.Codigo!), Times.Once);
    }

    [TestMethod]
    public void Agregar_NombreNulo_LanzaExcepcion()
    {
        _producto.Nombre = null;

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_NombreCorto_LanzaExcepcion()
    {
        _producto.Nombre = "Corto";

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_CodigoCorto_LanzaExcepcion()
    {
        _producto.Codigo = "AB";

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_DescripcionCorta_LanzaExcepcion()
    {
        _producto.Descripcion = "Corta";

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_SinImagenes_LanzaExcepcion()
    {
        _producto.LinksImagenes = [];

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_MasDeTresImagenes_LanzaExcepcion()
    {
        _producto.LinksImagenes = ["img1.jpg", "img2.jpg", "img3.jpg", "img4.jpg"];

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Obtener_ProductoExistente_RetornaProducto()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns(_producto);

        var resultado = _servicio.Obtener(_producto.Id);

        Assert.AreEqual(_producto, resultado);
    }

    [TestMethod]
    public void Obtener_ProductoNoExiste_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(It.IsAny<Guid>())).Returns((Producto?)null);

        Assert.ThrowsException<ExcepcionProductoNoEncontrado>(
            () => _servicio.Obtener(Guid.NewGuid()));
    }

    [TestMethod]
    public void ObtenerTodos_RetornaLista()
    {
        var lista = new List<Producto> { _producto };
        _repositorioMock.Setup(r => r.ObtenerTodos()).Returns(lista);

        var resultado = _servicio.ObtenerTodos().ToList();

        Assert.AreEqual(1, resultado.Count);
    }

    [TestMethod]
    public void ObtenerActivos_SoloRetornaProductosActivos()
    {
        var productoInactivo = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Producto inactivo",
            EstadoActivo = false
        };
        var lista = new List<Producto> { _producto, productoInactivo };
        _repositorioMock.Setup(r => r.ObtenerPorFiltros(null, null, null)).Returns(lista);

        var resultado = _servicio.ObtenerActivos(null, null, null).ToList();

        Assert.AreEqual(1, resultado.Count);
        Assert.IsTrue(resultado.All(p => p.EstadoActivo));
    }

    [TestMethod]
    public void ObtenerPorFiltros_RetornaLista()
    {
        var lista = new List<Producto> { _producto };
        _repositorioMock.Setup(r => r.ObtenerPorFiltros(null, null, null)).Returns(lista);

        var resultado = _servicio.ObtenerPorFiltros(null, null, null).ToList();

        Assert.AreEqual(1, resultado.Count);
    }

    [TestMethod]
    public void Modificar_ProductoValido_LlamaRepositorio()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns(_producto);
        _repositorioMock.Setup(r => r.Modificar(_producto));
        _auditoriaRepositorioMock.Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        _servicio.Modificar(_producto, "admin@test.com");

        _repositorioMock.Verify(r => r.Modificar(_producto), Times.Once);
    }

    [TestMethod]
    public void Modificar_ProductoNoExiste_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns((Producto?)null);

        Assert.ThrowsException<ExcepcionProductoNoEncontrado>(
            () => _servicio.Modificar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Modificar_NombreInvalido_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns(_producto);
        _producto.Nombre = "Corto";

        Assert.ThrowsException<ExcepcionProductoInvalido>(
            () => _servicio.Modificar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_CodigoYaExiste_LanzaExcepcion()
    {
        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(_producto.Codigo!))
            .Returns(_producto);

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_ProductoValido_RegistraAuditoria()
    {
        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(_producto.Codigo!))
            .Returns((Producto?)null);
        _repositorioMock
            .Setup(r => r.Agregar(_producto))
            .Returns(_producto);
        _auditoriaRepositorioMock
            .Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        _servicio.Agregar(_producto, "admin@test.com");

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [TestMethod]
    public void Agregar_ProductoInvalido_NoRegistraAuditoria()
    {
        _producto.Nombre = "Corto";

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }

    [TestMethod]
    public void Agregar_CodigoDuplicado_NoRegistraAuditoria()
    {
        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(_producto.Codigo!))
            .Returns(_producto);

        Assert.ThrowsException<ExcepcionProductoInvalido>(() => _servicio.Agregar(_producto, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }

    [TestMethod]
    public void Modificar_ProductoValido_RegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns(_producto);
        _repositorioMock.Setup(r => r.Modificar(_producto));
        _auditoriaRepositorioMock
            .Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        _servicio.Modificar(_producto, "admin@test.com");

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [TestMethod]
    public void Modificar_ProductoInexistente_NoRegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns((Producto?)null);

        Assert.ThrowsException<ExcepcionProductoNoEncontrado>(
            () => _servicio.Modificar(_producto, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }

    [TestMethod]
    public void Modificar_ProductoInvalido_NoRegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Obtener(_producto.Id)).Returns(_producto);
        _producto.Nombre = "Corto";

        Assert.ThrowsException<ExcepcionProductoInvalido>(
            () => _servicio.Modificar(_producto, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }

    [TestMethod]
    public void ImportarProductos_ConImportadorYProductosValidos_ImportaYAgregaLosProductos()
    {
        var stream = new MemoryStream();
        var importadorMock = new Mock<IImportador>(MockBehavior.Strict);
        var productosAImportar = new List<Producto> { _producto };

        _importadorManagerMock
            .Setup(m => m.ObtenerImportador("TestImporter"))
            .Returns(importadorMock.Object);

        importadorMock
            .Setup(i => i.Importar(stream))
            .Returns(productosAImportar);

        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(_producto.Codigo!))
            .Returns((Producto?)null);

        _repositorioMock
            .Setup(r => r.Agregar(_producto))
            .Returns(_producto);

        _auditoriaRepositorioMock
            .Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        var resultado = _servicio.ImportarProductos("TestImporter", stream, "admin@test.com").ToList();

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(_producto, resultado[0]);
        _importadorManagerMock.Verify(m => m.ObtenerImportador("TestImporter"), Times.Once);
        importadorMock.Verify(i => i.Importar(stream), Times.Once);
        _repositorioMock.Verify(r => r.ObtenerPorCodigo(_producto.Codigo!), Times.Once);
        _repositorioMock.Verify(r => r.Agregar(_producto), Times.Once);
        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [TestMethod]
    public void ImportarProductos_ConProductoInvalido_LanzaExcepcionYNoPersisteNinguno()
    {
        var stream = new MemoryStream();
        var importadorMock = new Mock<IImportador>(MockBehavior.Strict);

        var productoValido = _producto;
        var productoInvalido = new Producto
        {
            Nombre = "Corto",
            Codigo = "PROD02",
            Descripcion = "Descripcion corta",
            Precio = 100,
            LinksImagenes = ["imagen.jpg"]
        };
        var productosAImportar = new List<Producto> { productoValido, productoInvalido };

        _importadorManagerMock
            .Setup(m => m.ObtenerImportador("TestImporter"))
            .Returns(importadorMock.Object);

        importadorMock
            .Setup(i => i.Importar(stream))
            .Returns(productosAImportar);

        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(productoValido.Codigo!))
            .Returns((Producto?)null);

        Assert.ThrowsException<ExcepcionProductoInvalido>(() =>
            _servicio.ImportarProductos("TestImporter", stream, "admin@test.com"));

        _repositorioMock.Verify(r => r.Agregar(It.IsAny<Producto>()), Times.Never);
    }

    [TestMethod]
    public void ImportarProductos_ConCodigoYaExistente_LanzaExcepcionYNoPersisteNinguno()
    {
        var stream = new MemoryStream();
        var importadorMock = new Mock<IImportador>(MockBehavior.Strict);
        var productosAImportar = new List<Producto> { _producto };

        _importadorManagerMock
            .Setup(m => m.ObtenerImportador("TestImporter"))
            .Returns(importadorMock.Object);

        importadorMock
            .Setup(i => i.Importar(stream))
            .Returns(productosAImportar);

        _repositorioMock
            .Setup(r => r.ObtenerPorCodigo(_producto.Codigo!))
            .Returns(_producto);

        var ex = Assert.ThrowsException<ExcepcionProductoInvalido>(() =>
            _servicio.ImportarProductos("TestImporter", stream, "admin@test.com"));

        Assert.AreEqual($"Ya existe un producto con el código '{_producto.Codigo}'.", ex.Message);
        _repositorioMock.Verify(r => r.Agregar(It.IsAny<Producto>()), Times.Never);
    }
}
