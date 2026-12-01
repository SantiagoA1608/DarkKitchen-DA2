using Dominio;
using Dominio.Excepciones;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers.TipoEntrega;
using WebAPI.Controllers.TipoEntrega.Modelos.Entrada;
using WebAPI.Controllers.TipoEntrega.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class TipoEntregaControllerTest
{
    private Mock<ITipoEntregaServicio> _mockServicio = null;
    private TipoEntregaController _controller = null;

    [TestInitialize]
    public void Initialize()
    {
        _mockServicio = new Mock<ITipoEntregaServicio>();
        _controller = new TipoEntregaController(_mockServicio.Object);
    }

    [TestMethod]
    public void CrearTipoEntrega_Retorna201ConTipoEntregaResponse()
    {
        var request = new TipoEntregaRequest() { Nombre = "Nombre Valido", Precio = 100 };
        var creado = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = request.Nombre, Precio = request.Precio };
        _mockServicio.Setup(s => s.CrearTipoEntrega(It.IsAny<TipoEntrega>())).Returns(creado);

        var resultado = _controller.CrearTipoEntrega(request);

        var created = resultado as CreatedAtActionResult;
        Assert.IsNotNull(created);
        var respone = created!.Value as TipoEntregaResponse;
        Assert.AreEqual(creado.Id, respone!.Id);
    }

    [TestMethod]
    public void ObtenerTipoEntregaPorNombre_Retorna200ConTipoEntregaResponse()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Express", Precio = 250 };
        _mockServicio.Setup(s => s.ObtenerTipoEntrega("Express")).Returns(tipoEntrega);

        var resultado = _controller.ObtenerPorNombre("Express");

        var ok = resultado as OkObjectResult;
        Assert.IsNotNull(ok);
        var response = ok!.Value as TipoEntregaResponse;
        Assert.AreEqual(tipoEntrega.Id, response!.Id);
        Assert.AreEqual(tipoEntrega.Nombre, response.Nombre);
    }

    [TestMethod]
    public void ModificarTipoEntrega_Retorna200()
    {
        var request = new TipoEntregaRequest() { Nombre = "Nombre Modificado", Precio = 200 };
        var id = Guid.NewGuid();
        _mockServicio.Setup(s => s.ModificarTipoEntrega(It.IsAny<TipoEntrega>())).Verifiable();

        var resultado = _controller.ModificarTipoEntrega(id, request);

        var ok = resultado as OkObjectResult;
        Assert.IsNotNull(ok);
        _mockServicio.Verify(s => s.ModificarTipoEntrega(It.IsAny<TipoEntrega>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void ModificarTipoEntregaNoExiste_Retorna404()
    {
        var request = new TipoEntregaRequest() { Nombre = "Nombre Modificado", Precio = 200 };
        _mockServicio.Setup(s => s.ModificarTipoEntrega(It.IsAny<TipoEntrega>())).Throws(new ExcepcionTipoEntregaInvalido("No se encontró el tipo de entrega"));

        _controller.ModificarTipoEntrega(Guid.NewGuid(), request);
    }

    [TestMethod]
    public void ObtenerTodosTiposEntrega_Retorna200ConLista()
    {
        var lista = new List<TipoEntrega>
        {
            new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Express", Precio = 250 },
            new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "En el día", Precio = 200 }
        };
        _mockServicio.Setup(s => s.ObtenerTodos()).Returns(lista);

        var resultado = _controller.ObtenerTodos();

        var ok = resultado as OkObjectResult;
        Assert.IsNotNull(ok);
        var response = ok!.Value as IEnumerable<TipoEntregaResponse>;
        Assert.AreEqual(2, response!.Count());
    }
}
