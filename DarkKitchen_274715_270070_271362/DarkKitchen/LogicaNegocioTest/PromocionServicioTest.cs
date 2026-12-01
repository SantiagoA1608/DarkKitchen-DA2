using Dominio;
using Dominio.Excepciones;
using IDataAccess;
using LogicaNegocio;
using Moq;

namespace LogicaNegocioTest;

[TestClass]
public class PromocionServicioTest
{
    private Mock<IPromocionRepositorio> _repositorioMock = null!;
    private Mock<IAuditoriaRepositorio> _auditoriaRepositorioMock = null!;
    private PromocionServicio _servicio = null!;
    private Promocion _promocion = null!;

    [TestInitialize]
    public void SetUp()
    {
        _repositorioMock = new Mock<IPromocionRepositorio>(MockBehavior.Strict);
        _auditoriaRepositorioMock = new Mock<IAuditoriaRepositorio>(MockBehavior.Strict);
        _servicio = new PromocionServicio(_repositorioMock.Object, _auditoriaRepositorioMock.Object);
        _promocion = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Black Friday",
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30),
            PorcentajeDescuento = 10
        };
    }

    [TestMethod]
    public void Agregar_PromocionValida_LlamaRepositorio()
    {
        _repositorioMock.Setup(r => r.Agregar(_promocion)).Returns(_promocion);
        _auditoriaRepositorioMock.Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        var resultado = _servicio.Agregar(_promocion, "admin@test.com");

        Assert.AreEqual(_promocion, resultado);
        _repositorioMock.Verify(r => r.Agregar(_promocion), Times.Once);
    }

    [TestMethod]
    public void Agregar_NombreNulo_LanzaExcepcion()
    {
        _promocion.Nombre = null;

        Assert.ThrowsException<ExcepcionPromocionInvalida>(() => _servicio.Agregar(_promocion, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_FechasInvalidas_LanzaExcepcion()
    {
        _promocion.FechaHasta = _promocion.FechaDesde;

        Assert.ThrowsException<ExcepcionPromocionInvalida>(() => _servicio.Agregar(_promocion, "admin@test.com"));
    }

    [TestMethod]
    public void Agregar_PorcentajeInvalido_LanzaExcepcion()
    {
        _promocion.PorcentajeDescuento = 0;

        Assert.ThrowsException<ExcepcionPromocionInvalida>(() => _servicio.Agregar(_promocion, "admin@test.com"));
    }

    [TestMethod]
    public void Obtener_PromocionExistente_RetornaPromocion()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);

        var resultado = _servicio.Obtener(_promocion.Id);

        Assert.AreEqual(_promocion, resultado);
    }

    [TestMethod]
    public void Obtener_PromocionNoExiste_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(It.IsAny<Guid>())).Returns((Promocion?)null);

        Assert.ThrowsException<ExcepcionPromocionNoEncontrada>(() => _servicio.Obtener(Guid.NewGuid()));
    }

    [TestMethod]
    public void ObtenerTodos_RetornaLista()
    {
        var lista = new List<Promocion> { _promocion };
        _repositorioMock.Setup(r => r.ObtenerTodos()).Returns(lista);

        var resultado = _servicio.ObtenerTodos().ToList();

        Assert.AreEqual(1, resultado.Count);
        CollectionAssert.Contains(resultado, _promocion);
    }

    [TestMethod]
    public void ObtenerVigentes_RetornaPromocionesVigentes()
    {
        var fecha = new DateTime(2026, 1, 27);
        var lista = new List<Promocion> { _promocion };
        _repositorioMock.Setup(r => r.ObtenerVigentes(fecha)).Returns(lista);

        var resultado = _servicio.ObtenerVigentes(fecha).ToList();

        Assert.AreEqual(1, resultado.Count);
        CollectionAssert.Contains(resultado, _promocion);
    }

    [TestMethod]
    public void Modificar_PromocionValida_LlamaRepositorio()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _repositorioMock.Setup(r => r.Modificar(_promocion));
        _auditoriaRepositorioMock.Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        _servicio.Modificar(_promocion, "admin@test.com");

        _repositorioMock.Verify(r => r.Modificar(_promocion), Times.Once);
    }

    [TestMethod]
    public void Modificar_PromocionNoExiste_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns((Promocion?)null);

        Assert.ThrowsException<ExcepcionPromocionNoEncontrada>(
            () => _servicio.Modificar(_promocion, "admin@test.com"));
    }

    [TestMethod]
    public void Modificar_NombreNulo_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _promocion.Nombre = null;

        Assert.ThrowsException<ExcepcionPromocionInvalida>(
            () => _servicio.Modificar(_promocion, "admin@test.com"));
    }

    [TestMethod]
    public void AgregarProducto_SinConflicto_LlamaRepositorio()
    {
        var productoId = Guid.NewGuid();
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _repositorioMock
            .Setup(r => r.ObtenerTodos())
            .Returns([]);
        _repositorioMock.Setup(r => r.AgregarProducto(_promocion.Id, productoId));

        _servicio.AgregarProducto(_promocion.Id, productoId);

        _repositorioMock.Verify(r => r.AgregarProducto(_promocion.Id, productoId), Times.Once);
    }

    [TestMethod]
    public void AgregarProducto_PromocionNoExiste_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns((Promocion?)null);

        Assert.ThrowsException<ExcepcionPromocionNoEncontrada>(() => _servicio.AgregarProducto(_promocion.Id, Guid.NewGuid()));
    }

    [TestMethod]
    public void AgregarProducto_ProductoYaEnOtraPromocionVigente_LanzaExcepcion()
    {
        var productoId = Guid.NewGuid();
        var producto = new Producto { Id = productoId };
        var otraPromocion = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Otra Promo",
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30),
            PorcentajeDescuento = 5,
            Productos = [producto]
        };

        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _repositorioMock
            .Setup(r => r.ObtenerTodos())
            .Returns([otraPromocion]);

        Assert.ThrowsException<ExcepcionPromocionInvalida>(() => _servicio.AgregarProducto(_promocion.Id, productoId));
    }

    [TestMethod]
    public void QuitarProducto_PromocionExistente_LlamaRepositorio()
    {
        var productoId = Guid.NewGuid();
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _repositorioMock.Setup(r => r.QuitarProducto(_promocion.Id, productoId));

        _servicio.QuitarProducto(_promocion.Id, productoId);

        _repositorioMock.Verify(r => r.QuitarProducto(_promocion.Id, productoId), Times.Once);
    }

    [TestMethod]
    public void QuitarProducto_PromocionNoExiste_LanzaExcepcion()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns((Promocion?)null);

        Assert.ThrowsException<ExcepcionPromocionNoEncontrada>(() => _servicio.QuitarProducto(_promocion.Id, Guid.NewGuid()));
    }

    [TestMethod]
    public void AgregarProducto_ProductoYaEnEstaPromocion_LanzaExcepcion()
    {
        var productoId = Guid.NewGuid();
        var producto = new Producto { Id = productoId };
        _promocion.Productos = [producto];

        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);

        Assert.ThrowsException<ExcepcionPromocionInvalida>(() => _servicio.AgregarProducto(_promocion.Id, productoId));
    }

    [TestMethod]
    public void Agregar_PromocionValida_RegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Agregar(_promocion)).Returns(_promocion);
        _auditoriaRepositorioMock
            .Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        _servicio.Agregar(_promocion, "admin@test.com");

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [TestMethod]
    public void Agregar_PromocionInvalida_NoRegistraAuditoria()
    {
        _promocion.Nombre = null;

        Assert.ThrowsException<ExcepcionPromocionInvalida>(
            () => _servicio.Agregar(_promocion, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }

    [TestMethod]
    public void Modificar_PromocionValida_RegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _repositorioMock.Setup(r => r.Modificar(_promocion));
        _auditoriaRepositorioMock
            .Setup(a => a.Agregar(It.IsAny<RegistroAuditoria>()));

        _servicio.Modificar(_promocion, "admin@test.com");

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Once);
    }

    [TestMethod]
    public void Modificar_PromocionInexistente_NoRegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns((Promocion?)null);

        Assert.ThrowsException<ExcepcionPromocionNoEncontrada>(
            () => _servicio.Modificar(_promocion, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }

    [TestMethod]
    public void Modificar_PromocionInvalida_NoRegistraAuditoria()
    {
        _repositorioMock.Setup(r => r.Obtener(_promocion.Id)).Returns(_promocion);
        _promocion.Nombre = null;

        Assert.ThrowsException<ExcepcionPromocionInvalida>(
            () => _servicio.Modificar(_promocion, "admin@test.com"));

        _auditoriaRepositorioMock.Verify(a => a.Agregar(It.IsAny<RegistroAuditoria>()), Times.Never);
    }
}
