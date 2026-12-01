using Dominio;
using IDataAccess;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers.Auditorias;
using WebAPI.Controllers.Auditorias.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class AuditoriaControllerTests
{
    private Mock<IAuditoriaRepositorio> _repositorioMock = null!;
    private AuditoriaController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _repositorioMock = new Mock<IAuditoriaRepositorio>(MockBehavior.Strict);
        _controller = new AuditoriaController(_repositorioMock.Object);
    }

    [TestMethod]
    public void ObtenerPorFiltros_ConRegistros_Retorna200ConLista()
    {
        var fechaDesde = DateTime.Now.AddHours(-1);
        var fechaHasta = DateTime.Now.AddHours(1);
        var registros = new List<RegistroAuditoria>
        {
            new RegistroAuditoria
            {
                Id = Guid.NewGuid(),
                FechaHora = DateTime.Now,
                NombreEntidad = "PRODUCTO",
                IdEntidad = Guid.NewGuid(),
                DescripcionCambio = "Producto creado: nombre 'Test'",
                UsuarioResponsable = "admin@test.com"
            }
        };
        _repositorioMock.Setup(r => r.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null))
            .Returns(registros);

        var resultado = _controller.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<RegistroAuditoriaResponse>;
        Assert.AreEqual(1, response!.Count());
    }

    [TestMethod]
    public void ObtenerPorFiltros_SinRegistros_Retorna200ConListaVacia()
    {
        var fechaDesde = DateTime.Now.AddHours(-1);
        var fechaHasta = DateTime.Now.AddHours(1);
        _repositorioMock.Setup(r => r.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null))
            .Returns([]);

        var resultado = _controller.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        var response = okResult!.Value as IEnumerable<RegistroAuditoriaResponse>;
        Assert.IsFalse(response!.Any());
    }

    [TestMethod]
    public void ObtenerPorFiltros_FechaDesdeIgualAFechaHasta_Retorna400()
    {
        var fecha = DateTime.Now;

        var resultado = _controller.ObtenerPorFiltros(fecha, fecha, "PRODUCTO", null);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void ObtenerPorFiltros_FechaDesdeMayorAFechaHasta_Retorna400()
    {
        var fechaDesde = DateTime.Now.AddHours(1);
        var fechaHasta = DateTime.Now;

        var resultado = _controller.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null);

        Assert.IsInstanceOfType(resultado, typeof(BadRequestObjectResult));
    }
}
