using Dominio;
using Dominio.Excepciones;
using ILogicaNegocio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers.Promociones;
using WebAPI.Controllers.Promociones.Modelos.Entrada;
using WebAPI.Controllers.Promociones.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class PromocionesControllerTests
{
    private Mock<IPromocionServicio> _servicioMock = null!;
    private PromocionesController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _servicioMock = new Mock<IPromocionServicio>(MockBehavior.Strict);
        _controller = new PromocionesController(_servicioMock.Object);
        var usuario = new Usuario { Email = "admin@test.com" };
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["usuario"] = usuario;
    }

    [TestMethod]
    public void Agregar_PromocionValida_Retorna201ConPromocionResponse()
    {
        var request = new PromocionRequest
        {
            Nombre = "Black Friday",
            FechaDesde = new DateTime(2026, 11, 25),
            FechaHasta = new DateTime(2026, 11, 30),
            PorcentajeDescuento = 20
        };
        var creada = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Black Friday",
            FechaDesde = request.FechaDesde,
            FechaHasta = request.FechaHasta,
            PorcentajeDescuento = 20,
            Productos = []
        };
        _servicioMock.Setup(s => s.Agregar(It.IsAny<Promocion>(), "admin@test.com")).Returns(creada);

        var resultado = _controller.Agregar(request);

        Assert.IsInstanceOfType(resultado, typeof(CreatedAtActionResult));
        var createdResult = resultado as CreatedAtActionResult;
        Assert.IsInstanceOfType(createdResult!.Value, typeof(PromocionResponse));
        var response = createdResult.Value as PromocionResponse;
        Assert.AreEqual(creada.Id, response!.Id);
        Assert.AreEqual(creada.Nombre, response.Nombre);
    }

    [TestMethod]
    public void Agregar_PromocionInvalida_Retorna400()
    {
        var request = new PromocionRequest { Nombre = string.Empty };
        _servicioMock.Setup(s => s.Agregar(It.IsAny<Promocion>(), "admin@test.com"))
            .Throws(new ExcepcionPromocionInvalida("El nombre no puede ser nulo ni vacío"));

        var resultado = _controller.Agregar(request);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void Obtener_PromocionExistente_Retorna200ConPromocionResponse()
    {
        var id = Guid.NewGuid();
        var promocion = new Promocion
        {
            Id = id,
            Nombre = "Semana de Turismo",
            FechaDesde = new DateTime(2026, 3, 29),
            FechaHasta = new DateTime(2026, 4, 4),
            PorcentajeDescuento = 15,
            Productos = []
        };
        _servicioMock.Setup(s => s.Obtener(id)).Returns(promocion);

        var resultado = _controller.Obtener(id);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        Assert.IsInstanceOfType(okResult!.Value, typeof(PromocionResponse));

        var response = okResult.Value as PromocionResponse;
        Assert.AreEqual(id, response!.Id);
        Assert.AreEqual("Semana de Turismo", response.Nombre);
    }

    [TestMethod]
    public void Obtener_PromocionInexistente_Retorna404()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.Obtener(id))
            .Throws(new ExcepcionPromocionNoEncontrada(id));

        var resultado = _controller.Obtener(id);

        Assert.IsInstanceOfType(resultado, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public void ObtenerPromociones_SinFecha_Retorna200ConTodas()
    {
        var lista = new List<Promocion>
        {
            new Promocion { Id = Guid.NewGuid(), Nombre = "Promo 1", Productos = [] },
            new Promocion { Id = Guid.NewGuid(), Nombre = "Promo 2", Productos = [] }
        };
        _servicioMock.Setup(s => s.ObtenerTodos()).Returns(lista);

        var resultado = _controller.ObtenerPromociones(null);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<PromocionResponse>;
        Assert.AreEqual(2, response!.Count());
    }

    [TestMethod]
    public void ObtenerPromociones_SinFecha_ListaVacia_Retorna200ConListaVacia()
    {
        _servicioMock.Setup(s => s.ObtenerTodos()).Returns([]);

        var resultado = _controller.ObtenerPromociones(null);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<PromocionResponse>;
        Assert.IsFalse(response!.Any());
    }

    [TestMethod]
    public void ObtenerPromociones_ConFecha_Retorna200ConVigentes()
    {
        var fecha = new DateTime(2026, 4, 1);
        var lista = new List<Promocion>
        {
            new Promocion { Id = Guid.NewGuid(), Nombre = "Promo Vigente", Productos = [] }
        };
        _servicioMock.Setup(s => s.ObtenerVigentes(fecha)).Returns(lista);

        var resultado = _controller.ObtenerPromociones(fecha);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<PromocionResponse>;
        Assert.AreEqual(1, response!.Count());
    }

    [TestMethod]
    public void Modificar_PromocionValida_Retorna200()
    {
        var id = Guid.NewGuid();
        var request = new PromocionRequest
        {
            Nombre = "Promo Modificada",
            FechaDesde = new DateTime(2026, 5, 1),
            FechaHasta = new DateTime(2026, 5, 31),
            PorcentajeDescuento = 15
        };
        _servicioMock.Setup(s => s.Modificar(It.IsAny<Promocion>(), "admin@test.com"));

        var resultado = _controller.Modificar(id, request);

        Assert.IsInstanceOfType(resultado, typeof(OkResult));
        _servicioMock.Verify(s => s.Modificar(It.IsAny<Promocion>(), "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void Modificar_PromocionInexistente_Retorna404()
    {
        var id = Guid.NewGuid();
        var request = new PromocionRequest { Nombre = "Promo" };
        _servicioMock.Setup(s => s.Modificar(It.IsAny<Promocion>(), "admin@test.com"))
            .Throws(new ExcepcionPromocionNoEncontrada(id));

        var resultado = _controller.Modificar(id, request);

        Assert.IsInstanceOfType(resultado, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public void Modificar_DatosInvalidos_Retorna400()
    {
        var id = Guid.NewGuid();
        var request = new PromocionRequest { Nombre = string.Empty };
        _servicioMock.Setup(s => s.Modificar(It.IsAny<Promocion>(), "admin@test.com"))
            .Throws(new ExcepcionPromocionInvalida("El nombre no puede ser nulo ni vacío"));

        var resultado = _controller.Modificar(id, request);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void AgregarProducto_IdsValidos_Retorna200()
    {
        var promocionId = Guid.NewGuid();
        var productoId = Guid.NewGuid();
        _servicioMock.Setup(s => s.AgregarProducto(promocionId, productoId));

        var resultado = _controller.AgregarProducto(promocionId, productoId);

        Assert.IsInstanceOfType(resultado, typeof(OkResult));
        _servicioMock.Verify(s => s.AgregarProducto(promocionId, productoId), Times.Once);
    }

    [TestMethod]
    public void AgregarProducto_PromocionInexistente_Retorna404()
    {
        var promocionId = Guid.NewGuid();
        var productoId = Guid.NewGuid();
        _servicioMock.Setup(s => s.AgregarProducto(promocionId, productoId))
            .Throws(new ExcepcionPromocionNoEncontrada(promocionId));

        var resultado = _controller.AgregarProducto(promocionId, productoId);

        Assert.IsInstanceOfType(resultado, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public void AgregarProducto_ProductoYaEnOtraPromocion_Retorna400()
    {
        var promocionId = Guid.NewGuid();
        var productoId = Guid.NewGuid();
        _servicioMock.Setup(s => s.AgregarProducto(promocionId, productoId))
            .Throws(new ExcepcionPromocionInvalida("El producto ya está asociado a otra promoción vigente"));

        var resultado = _controller.AgregarProducto(promocionId, productoId);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void QuitarProducto_IdsValidos_Retorna200()
    {
        var promocionId = Guid.NewGuid();
        var productoId = Guid.NewGuid();
        _servicioMock.Setup(s => s.QuitarProducto(promocionId, productoId));

        var resultado = _controller.QuitarProducto(promocionId, productoId);

        Assert.IsInstanceOfType(resultado, typeof(OkResult));
        _servicioMock.Verify(s => s.QuitarProducto(promocionId, productoId), Times.Once);
    }

    [TestMethod]
    public void QuitarProducto_PromocionInexistente_Retorna404()
    {
        var promocionId = Guid.NewGuid();
        var productoId = Guid.NewGuid();
        _servicioMock.Setup(s => s.QuitarProducto(promocionId, productoId))
            .Throws(new ExcepcionPromocionNoEncontrada(promocionId));

        var resultado = _controller.QuitarProducto(promocionId, productoId);

        Assert.IsInstanceOfType(resultado, typeof(NotFoundObjectResult));
    }
}
