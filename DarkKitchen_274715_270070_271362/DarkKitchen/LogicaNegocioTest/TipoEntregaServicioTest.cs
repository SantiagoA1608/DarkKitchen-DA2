using Dominio;
using Dominio.Excepciones;
using IDataAccess;
using LogicaNegocio;
using Moq;

namespace LogicaNegocioTest;

[TestClass]
public class TipoEntregaServicioTest
{
    private Mock<ITipoDeEntregaRepositorio> _repoMock = null!;
    private TipoEntrega _tp = null!;
    private TipoEntregaServicio _servicioEntrega = null!;

    [TestInitialize]
    public void Initialize()
    {
        _repoMock = new Mock<ITipoDeEntregaRepositorio>();
        _tp = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100, };
        _servicioEntrega = new TipoEntregaServicio(_repoMock.Object);
    }

    [TestMethod]
    public void AgregarTipoEntrega_SeAgregaCorrectamente()
    {
        _repoMock.Setup(r => r.Agregar(It.IsAny<TipoEntrega>())).Returns(_tp);
        TipoEntrega resultado = _servicioEntrega.CrearTipoEntrega(_tp);
        Assert.AreEqual(_tp.Id, resultado.Id);
        _repoMock.Verify(r => r.Agregar(It.IsAny<TipoEntrega>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void TipoDeEntregaYaExiste_LanzaExcepcion()
    {
        _repoMock.Setup(r => r.ObtenerPorNombre(_tp.Nombre)).Returns(_tp);

        _servicioEntrega.CrearTipoEntrega(_tp);
    }

    [TestMethod]
    public void ObtenerTipoEntrega_NoLanzaExcepcion()
    {
        _repoMock.Setup(r => r.ObtenerPorNombre(_tp.Nombre)).Returns(_tp);
        var tipoEntrega = _servicioEntrega.ObtenerTipoEntrega(_tp.Nombre);
        Assert.IsNotNull(tipoEntrega);
        _repoMock.Verify(r => r.ObtenerPorNombre(_tp.Nombre), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void ObtenerTipoEntregaNoEncuentra_LanzaExcepcion()
    {
        _repoMock.Setup(r => r.ObtenerPorNombre(_tp.Nombre)).Returns((TipoEntrega?)null);

        _servicioEntrega.ObtenerTipoEntrega(_tp.Nombre);
    }

    [TestMethod]
    public void EliminarTipoEntrega_NoLanzaExcepcion()
    {
        _repoMock.Setup(r => r.ObtenerPorNombre(_tp.Nombre)).Returns(_tp);
        _repoMock.Setup(r => r.Eliminar(_tp)).Verifiable();

        _servicioEntrega.EliminarTipoEntrega(_tp.Nombre);

        _repoMock.Verify(r => r.ObtenerPorNombre(_tp.Nombre), Times.Once);
        _repoMock.Verify(r => r.Eliminar(_tp), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void EliminarTipoEncuestaNoEncontrada_LanzaExcepcion()
    {
        _repoMock.Setup(r => r.ObtenerPorNombre(_tp.Nombre)).Returns((TipoEntrega?)null);

        _servicioEntrega.EliminarTipoEntrega(_tp.Nombre);
    }

    [TestMethod]
    public void ModificarTipoEntrega_SeModificaCorrectamente()
    {
        var tpModificado = new TipoEntrega() { Id = _tp.Id, Nombre = "Nombre Modificado", Precio = 200 };
        _repoMock.Setup(r => r.Obtener(_tp.Id)).Returns(_tp);
        _repoMock.Setup(r => r.Modificar(It.IsAny<TipoEntrega>())).Verifiable();

        _servicioEntrega.ModificarTipoEntrega(tpModificado);

        _repoMock.Verify(r => r.Modificar(It.IsAny<TipoEntrega>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void ModificarTipoEntregaNoExiste_LanzaExcepcion()
    {
        _repoMock.Setup(r => r.Obtener(It.IsAny<Guid>())).Returns((TipoEntrega?)null);

        _servicioEntrega.ModificarTipoEntrega(_tp);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void ModificarTipoEntrega_NombreYaUsadoPorOtro_LanzaExcepcion()
    {
        var otroTp = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Express" };
        var tpModificado = new TipoEntrega() { Id = _tp.Id, Nombre = "Express", Precio = 200 };

        _repoMock.Setup(r => r.Obtener(_tp.Id)).Returns(_tp);
        _repoMock.Setup(r => r.ObtenerPorNombre("Express")).Returns(otroTp);

        _servicioEntrega.ModificarTipoEntrega(tpModificado);
    }

    [TestMethod]
    public void ModificarTipoEntrega_MismoNombreMismoId_NoLanzaExcepcion()
    {
        var tpModificado = new TipoEntrega() { Id = _tp.Id, Nombre = _tp.Nombre, Precio = 200 };

        _repoMock.Setup(r => r.Obtener(_tp.Id)).Returns(_tp);
        _repoMock.Setup(r => r.ObtenerPorNombre(_tp.Nombre)).Returns(_tp);
        _repoMock.Setup(r => r.Modificar(It.IsAny<TipoEntrega>())).Verifiable();

        _servicioEntrega.ModificarTipoEntrega(tpModificado);

        _repoMock.Verify(r => r.Modificar(It.IsAny<TipoEntrega>()), Times.Once);
    }

    [TestMethod]
    public void ObtenerTodosTiposEntrega_RetornaLista()
    {
        var lista = new List<TipoEntrega>
        {
            _tp, new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Express", Precio = 250 }
        };
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(lista);

        var resultado = _servicioEntrega.ObtenerTodos();

        Assert.AreEqual(2, resultado.Count());
        _repoMock.Verify(r => r.ObtenerTodos(), Times.Once);
    }
}
