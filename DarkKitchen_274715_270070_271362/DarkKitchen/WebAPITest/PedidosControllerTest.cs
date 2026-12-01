using Dominio;
using Dominio.Enums;
using ILogicaNegocio;
using ILogicaNegocio.Modelos;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers.Pedidos;
using WebAPI.Controllers.Pedidos.Modelos.Entrada;
using WebAPI.Controllers.Pedidos.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class PedidosControllerTest
{
    private Mock<IPedidoServicio> _servicioMock = null;
    private PedidosController _controller = null;

    [TestInitialize]
    public void Setup()
    {
        _servicioMock = new Mock<IPedidoServicio>(MockBehavior.Strict);
        _controller = new PedidosController(_servicioMock.Object);
    }

    [TestMethod]
    public void CrearPedido_Valido_Retorna201ConPedidoResponse()
    {
        var request = new PedidoRequest
        {
            ClienteId = Guid.NewGuid(),
            ListaItems = [new ItemsPedido { ProductoId = Guid.NewGuid(), Cantidad = 2 }],
            Direccion = "Calle 123 456",
            TipoEntregaId = Guid.NewGuid()
        };
        var creado = new Pedido { Id = Guid.NewGuid(), TipoEntregaId = request.TipoEntregaId };
        _servicioMock.Setup(s => s.CrearPedido(It.IsAny<Pedido>())).Returns(creado);

        var resultado = _controller.CrearPedido(request);

        var created = resultado as CreatedAtActionResult;
        Assert.IsNotNull(created);
        var response = created!.Value as PedidoResponse;
        Assert.AreEqual(creado.Id, response!.Id);
    }

    [TestMethod]
    public void Obtener_Existente_Retorna200ConDetalle()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.ObtenerPedido(id)).Returns(new Pedido { Id = id });

        var resultado = _controller.Obtener(id);

        var ok = resultado as OkObjectResult;
        Assert.IsNotNull(ok);
        var detalle = ok!.Value as PedidoDetalleResponse;
        Assert.AreEqual(id, detalle!.Id);
    }

    [TestMethod]
    public void ConsultarMisPedidos_RangoYEstado_Retorna200ConResumen()
    {
        var clienteId = Guid.NewGuid();
        var desde = DateTime.Now.AddDays(-7);
        var hasta = DateTime.Now;
        _servicioMock.Setup(s => s.ConsultaPedidosComoCliente(desde, hasta, clienteId))
            .Returns([new Pedido { Id = Guid.NewGuid(), Estado = EstadoPedido.Pendiente }]);

        var resultado = _controller.ConsultarMisPedidos(clienteId, desde, hasta, EstadoPedido.Pendiente);

        var ok = resultado as OkObjectResult;
        var lista = (ok!.Value as IEnumerable<PedidoResumenResponse>)!.ToList();
        Assert.AreEqual(1, lista.Count);
    }

    [TestMethod]
    public void ConsultarPorEstado_Retorna200ConDetalle()
    {
        var desde = DateTime.Now.AddDays(-1);
        var hasta = DateTime.Now;
        _servicioMock.Setup(s => s.ConsultaPedidosPorEstado(desde, hasta, null, EstadoPedido.Preparado))
            .Returns([new Pedido { Id = Guid.NewGuid() }]);

        var resultado = _controller.ConsultarPorEstado(desde, hasta, null, EstadoPedido.Preparado);

        var ok = resultado as OkObjectResult;
        var lista = (ok!.Value as IEnumerable<PedidoDetalleResponse>)!.ToList();
        Assert.AreEqual(1, lista.Count);
    }

    [TestMethod]
    public void MarcarPreparado_Retorna200()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.ActualizarAPreparado(id));
        _servicioMock.Setup(s => s.ObtenerPedido(id))
            .Returns(new Pedido { Id = id, Estado = EstadoPedido.Preparado, FechaUltimoCambioEstado = DateTime.Now });

        var resultado = _controller.MarcarPreparado(id);

        var ok = resultado as OkObjectResult;
        var cambio = ok!.Value as CambioEstadoResponse;
        Assert.AreEqual(EstadoPedido.Preparado, cambio!.Estado);
    }

    [TestMethod]
    public void Cancelar_Retorna200()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.CancelarPedido(id));
        _servicioMock.Setup(s => s.ObtenerPedido(id))
            .Returns(new Pedido { Id = id, Estado = EstadoPedido.Cancelado, FechaUltimoCambioEstado = DateTime.Now });

        var ok = _controller.Cancelar(id) as OkObjectResult;
        Assert.AreEqual(EstadoPedido.Cancelado, (ok!.Value as CambioEstadoResponse)!.Estado);
    }

    [TestMethod]
    public void MarcarEnCamino_Retorna200()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.ActualizarAEnCamino(id));
        _servicioMock.Setup(s => s.ObtenerPedido(id))
            .Returns(new Pedido { Id = id, Estado = EstadoPedido.EnCamino, FechaUltimoCambioEstado = DateTime.Now });

        var ok = _controller.MarcarEnCamino(id) as OkObjectResult;
        Assert.AreEqual(EstadoPedido.EnCamino, (ok!.Value as CambioEstadoResponse)!.Estado);
    }

    [TestMethod]
    public void Entregar_Retorna200()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.EntregarPedido(id));
        _servicioMock.Setup(s => s.ObtenerPedido(id))
            .Returns(new Pedido { Id = id, Estado = EstadoPedido.Entregado, FechaUltimoCambioEstado = DateTime.Now });

        var ok = _controller.Entregar(id) as OkObjectResult;
        Assert.AreEqual(EstadoPedido.Entregado, (ok!.Value as CambioEstadoResponse)!.Estado);
    }

    [TestMethod]
    public void MarcarNoEntregado_Retorna200()
    {
        var id = Guid.NewGuid();
        _servicioMock.Setup(s => s.MarcarNoEntregado(id));
        _servicioMock.Setup(s => s.ObtenerPedido(id))
            .Returns(new Pedido { Id = id, Estado = EstadoPedido.NoEntregado, FechaUltimoCambioEstado = DateTime.Now });

        var ok = _controller.MarcarNoEntregado(id) as OkObjectResult;
        Assert.AreEqual(EstadoPedido.NoEntregado, (ok!.Value as CambioEstadoResponse)!.Estado);
    }

    [TestMethod]
    public void ObtenerReporteVentas_Retorna200ConReporte()
    {
        var fechaDesde = new DateTime(2026, 1, 1);
        var fechaHasta = new DateTime(2026, 1, 31);
        var reporte = new ReporteVentasDto
        {
            TotalGeneral = 1500,
            Meses =
            [
                new VentasMensualesDto
                {
                    Anio = 2026,
                    Mes = 1,
                    TotalMes = 1500,
                    Clientes =
                    [
                        new VentasClienteDto
                        {
                            ClienteId = Guid.NewGuid(),
                            TotalGastado = 1500
                        }

                    ]
                }

            ]
        };
        _servicioMock
            .Setup(s => s.ObtenerReporteVentas(fechaDesde, fechaHasta))
            .Returns(reporte);

        var resultado = _controller.ObtenerReporteVentas(fechaDesde, fechaHasta);

        Assert.IsInstanceOfType(resultado, typeof(OkObjectResult));
        var okResult = resultado as OkObjectResult;
        Assert.AreEqual(reporte, okResult!.Value);
    }

    [TestMethod]
    public void MarcarDemorado_Retorna200()
    {
        var id = Guid.NewGuid();
        var pedido = new Pedido { Id = id, Estado = EstadoPedido.Demorado };
        _servicioMock.Setup(s => s.MarcarDemorado(id));
        _servicioMock.Setup(s => s.ObtenerPedido(id)).Returns(pedido);

        var result = _controller.MarcarDemorado(id);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public void Obtener_PedidoConTipoEntrega_RetornaTipoYCostoDeEnvio()
    {
        var id = Guid.NewGuid();
        var pedido = new Pedido
        {
            Id = id,
            TipoEntrega = new TipoEntrega { Nombre = "Express", Precio = 150 }
        };
        _servicioMock.Setup(s => s.ObtenerPedido(id)).Returns(pedido);

        var resultado = _controller.Obtener(id);

        var detalle = (resultado as OkObjectResult)!.Value as PedidoDetalleResponse;
        Assert.AreEqual("Express", detalle!.TipoEntrega);
        Assert.AreEqual(150, detalle.CostoEnvio);
    }
}
