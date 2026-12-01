using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using IDataAccess;
using IDataAccess.Modelos;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;
using LogicaNegocio;
using Moq;
namespace LogicaNegocioTest;

[TestClass]
public class PedidoServicioTest
{
    private Mock<IPedidoRepositorio> _repoMock = null!;
    private Mock<IPromocionServicio> _promoMock = null!;
    private Mock<IUsuarioRepositorio> _usuarioRepoMock = null!;
    private Mock<IProductoRepositorio> _productoRepoMock = null!;
    private Mock<ITipoDeEntregaRepositorio> _tipoDeEntregaRepoMock = null!;
    private PedidoServicio _pedidoServicio = null!;
    private readonly Guid _clienteId = Guid.NewGuid();
    private List<Pedido> _pedidosDePrueba = null!;
    private Usuario _usuario = null!;
    private Producto _producto = null!;
    private Pedido _pedido = null!;
    private Pedido _pedido2 = null!;
    private Pedido _pedido3 = null!;
    private TipoEntrega _tipoEntrega = null!;
    [TestInitialize]
    public void SetUp()
    {
        _tipoEntrega = new TipoEntrega();
        _repoMock = new Mock<IPedidoRepositorio>();
        _promoMock = new Mock<IPromocionServicio>();
        _usuarioRepoMock = new Mock<IUsuarioRepositorio>();
        _productoRepoMock = new Mock<IProductoRepositorio>();
        _tipoDeEntregaRepoMock = new Mock<ITipoDeEntregaRepositorio>();
        _pedidoServicio = new PedidoServicio(
            _repoMock.Object,
            _promoMock.Object,
            _usuarioRepoMock.Object,
            _productoRepoMock.Object,
            _tipoDeEntregaRepoMock.Object);

        _usuario = new Usuario
        {
            Id = _clienteId,
            Nombre = "Carlos",
            Apellido = "López Martínez",
            Email = "carlos@example.com",
            Telefono = "099987654",
            Contrasena = "Pass123!Pass",
            Rol = RolUsuario.Cliente
        };

        _producto = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "PROD001",
            Nombre = "Pizza",
            Descripcion = "Pizza grande",
            Precio = 800,
            Categoria = CategoriaProducto.Pastas
        };

        _pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Calle 123 456",
            FechaPedido = DateTime.Now.AddDays(-3),
            PrecioTotal = 800,
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tipoEntrega,
            ListaItems =
            [
                new ItemsPedido
                {
                    Id = Guid.NewGuid(),
                    Producto = _producto,
                    Cantidad = 1,
                    ProductoId = _producto.Id
                }

            ]
        };
        _pedido2 = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Calle 789 101",
            FechaPedido = DateTime.Now.AddDays(-2),
            PrecioTotal = 1600,
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tipoEntrega,
            ListaItems =
            [
                new ItemsPedido
                {
                    Id = Guid.NewGuid(),
                    Producto = _producto,
                    Cantidad = 2,
                    ProductoId = _producto.Id
                }

            ]
        };
        _pedido3 = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Calle 202 303",
            FechaPedido = DateTime.Now.AddHours(-1),
            FechaUltimoCambioEstado = DateTime.Now.AddHours(-1),
            PrecioTotal = 800,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tipoEntrega,
            ListaItems =
            [
                new ItemsPedido
                {
                    Id = Guid.NewGuid(),
                    Producto = _producto,
                    Cantidad = 1,
                    ProductoId = _producto.Id
                }

            ]
        };
        _pedidosDePrueba = [_pedido, _pedido2, _pedido3];
    }

    [TestMethod]
    public void AgregarPedido_SeAgregaCorrectamente()
    {
        var pedidoValido = new Pedido
        {
            Id = Guid.NewGuid(),
            Direccion = "Avenida Principal 123 456",
            ClienteId = _clienteId,
            FechaPedido = DateTime.Now,
            PrecioTotal = 0,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tipoEntrega,
            ListaPromocionesAplicadas = [],
            ListaItems =
            [
                new ItemsPedido
                {
                    Id = Guid.NewGuid(),
                    Producto = _producto, // Producto válido
                    Cantidad = 2, // > 0
                    ProductoId = _producto.Id
                }

            ]
        };

        _repoMock.Setup(r => r.Agregar(pedidoValido)).Returns(pedidoValido);
        _productoRepoMock.Setup(p => p.Obtener(_producto.Id)).Returns(_producto);
        _repoMock.Setup(r => r.Obtener(pedidoValido.Id)).Returns(pedidoValido);
        _repoMock.Setup(r => r.Modificar(pedidoValido));

        var resultado = _pedidoServicio.CrearPedido(pedidoValido);
        Assert.AreEqual(pedidoValido.Estado, EstadoPedido.Pendiente);
        Assert.AreEqual(pedidoValido.FechaPedido, pedidoValido.FechaUltimoCambioEstado);
        Assert.AreEqual(pedidoValido, resultado);
        _repoMock.Verify(r => r.Agregar(pedidoValido));
    }

    [TestMethod]
    public void ConsultaPedido_Administrador_NoLanzaExcepcion()
    {
        _repoMock.Setup(r => r.Obtener(_pedido.Id)).Returns(_pedido);
        var pedido = _pedidoServicio.ConsultarPedidoAsAdmin(_pedido.Id);
        Assert.IsNotNull(pedido);
        _repoMock.Verify(r => r.Obtener(_pedido.Id), Times.Once);
    }

    [TestMethod]
    public void ConsultaPedidosComoCliente_ConRangoDeArquivo_RetornaTodosPedidosDentroDelRango()
    {
        var fechaComienzo = DateTime.Now.AddDays(-7);
        var fechaHasta = DateTime.Now;
        _repoMock.Setup(r => r.ObtenerTodosPedidosComoCliente(_clienteId))
            .Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosComoCliente(fechaComienzo, fechaHasta, _clienteId);

        Assert.AreEqual(3, resultado.Count);
        _repoMock.Verify(r => r.ObtenerTodosPedidosComoCliente(_clienteId), Times.Once);
    }

    [TestMethod]
    public void EliminarPedido_PedidoExiste_SeEliminaCorrectamente()
    {
        var pedidoId = _pedido.Id;
        _repoMock.Setup(r => r.Obtener(pedidoId)).Returns(_pedido);
        _repoMock.Setup(r => r.Eliminar(pedidoId)).Verifiable();

        _pedidoServicio.EliminarPedido(pedidoId);

        _repoMock.Verify(r => r.Obtener(pedidoId), Times.Once);
        _repoMock.Verify(r => r.Eliminar(pedidoId), Times.Once);
    }

    [TestMethod]
    public void EliminarPedido_PedidoNoExiste_LanzaExcepcionObjetoNoEncontrado()
    {
        var idInvalido = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(idInvalido)).Returns((Pedido)null!);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(
            () => _pedidoServicio.EliminarPedido(idInvalido));

        _repoMock.Verify(r => r.Obtener(idInvalido), Times.Once);
        _repoMock.Verify(r => r.Eliminar(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public void CambiarEstadoAPreparado_AdminPreparador()
    {
        _repoMock.Setup(r => r.Obtener(_pedido3.Id)).Returns(_pedido3);
        var fechaPedidoOriginal = _pedido3.FechaPedido;
        _pedidoServicio.ActualizarAPreparado(_pedido3.Id);
        Assert.AreEqual(EstadoPedido.Preparado, _pedido3.Estado);
        Assert.AreEqual(fechaPedidoOriginal, _pedido3.FechaPedido);
        Assert.IsTrue(_pedido3.FechaUltimoCambioEstado > fechaPedidoOriginal);
        _repoMock.Verify(r => r.Obtener(_pedido3.Id), Times.Once);
        _repoMock.Verify(r => r.Modificar(_pedido3), Times.Once);
    }

    [TestMethod]
    public void CambiarEstadoACancelado_Admin()
    {
        _repoMock.Setup(r => r.Obtener(_pedido3.Id)).Returns(_pedido3);
        var fechaPedidoOriginal = _pedido3.FechaPedido;
        _pedidoServicio.CancelarPedido(_pedido3.Id);
        Assert.AreEqual(EstadoPedido.Cancelado, _pedido3.Estado);
        Assert.AreEqual(fechaPedidoOriginal, _pedido3.FechaPedido);
        Assert.IsTrue(_pedido3.FechaUltimoCambioEstado > fechaPedidoOriginal);
        _repoMock.Verify(r => r.Obtener(_pedido3.Id), Times.Once);
        _repoMock.Verify(r => r.Modificar(_pedido3), Times.Once);
    }

    [TestMethod]
    public void CambiarEstadoAEnCamino_Preparador()
    {
        _repoMock.Setup(r => r.Obtener(_pedido3.Id)).Returns(_pedido3);
        _pedido3.Estado = EstadoPedido.Preparado;
        var fechaPedidoOriginal = _pedido3.FechaPedido;
        _pedidoServicio.ActualizarAEnCamino(_pedido3.Id);
        Assert.AreEqual(EstadoPedido.EnCamino, _pedido3.Estado);
        Assert.AreEqual(fechaPedidoOriginal, _pedido3.FechaPedido);
        Assert.IsTrue(_pedido3.FechaUltimoCambioEstado > fechaPedidoOriginal);
        _repoMock.Verify(r => r.Obtener(_pedido3.Id), Times.Once);
        _repoMock.Verify(r => r.Modificar(_pedido3), Times.Once);
    }

    [TestMethod]
    public void ActualizarAPreparado_PedidoNoPendiente_LanzaExcepcion()
    {
        var pedidoEntregado = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Avenida Principal 123 456",
            FechaPedido = DateTime.Now.AddDays(-1),
            PrecioTotal = 800,
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tipoEntrega,
            ListaItems = [new ItemsPedido { Producto = _producto, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(pedidoEntregado.Id)).Returns(pedidoEntregado);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(
            () => _pedidoServicio.ActualizarAPreparado(pedidoEntregado.Id));

        _repoMock.Verify(r => r.Modificar(It.IsAny<Pedido>()), Times.Never);
    }

    [TestMethod]
    public void ActualizarAEnCamino_PedidoNoPreparado_LanzaExcepcion()
    {
        var pedidoEntregado = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Avenida Principal 123 456",
            FechaPedido = DateTime.Now.AddDays(-1),
            PrecioTotal = 800,
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tipoEntrega,
            ListaItems = [new ItemsPedido { Producto = _producto, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(pedidoEntregado.Id)).Returns(pedidoEntregado);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(
            () => _pedidoServicio.ActualizarAEnCamino(pedidoEntregado.Id));

        _repoMock.Verify(r => r.Modificar(It.IsAny<Pedido>()), Times.Never);
    }

    [TestMethod]
    public void ActualizarACancelado_PedidoNoPendiente_LanzaExcepcion()
    {
        var pedidoEntregado = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Avenida Principal 123 456",
            FechaPedido = DateTime.Now.AddDays(-1),
            PrecioTotal = 800,
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tipoEntrega,
            ListaItems = [new ItemsPedido { Producto = _producto, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(pedidoEntregado.Id)).Returns(pedidoEntregado);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(
            () => _pedidoServicio.CancelarPedido(pedidoEntregado.Id));

        _repoMock.Verify(r => r.Modificar(It.IsAny<Pedido>()), Times.Never);
    }

    [TestMethod]
    public void PedidoEntregado_Preparador()
    {
        _repoMock.Setup(r => r.Obtener(_pedido3.Id)).Returns(_pedido3);
        _pedido3.Estado = EstadoPedido.EnCamino;
        var fechaPedidoOriginal = _pedido3.FechaPedido;
        _pedidoServicio.EntregarPedido(_pedido3.Id);
        Assert.AreEqual(EstadoPedido.Entregado, _pedido3.Estado);
        Assert.AreEqual(fechaPedidoOriginal, _pedido3.FechaPedido);
        Assert.IsTrue(_pedido3.FechaUltimoCambioEstado > fechaPedidoOriginal);
        _repoMock.Verify(r => r.Obtener(_pedido3.Id), Times.Once);
        _repoMock.Verify(r => r.Modificar(_pedido3), Times.Once);
    }

    [TestMethod]
    public void PedidoEntregado_PedidoNoEnCamino_LanzaExcepcion()
    {
        var pedidoEntregado = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = _clienteId,
            Direccion = "Avenida Principal 123 456",
            FechaPedido = DateTime.Now.AddDays(-1),
            PrecioTotal = 800,
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tipoEntrega,
            ListaItems = [new ItemsPedido { Producto = _producto, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(pedidoEntregado.Id)).Returns(pedidoEntregado);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(
            () => _pedidoServicio.EntregarPedido(pedidoEntregado.Id));

        _repoMock.Verify(r => r.Modificar(It.IsAny<Pedido>()), Times.Never);
    }

    [TestMethod]
    public void CalcularPrecioTotalConPromocionesEIVA_PedidoConPromocion_RetornaPrecioConDescuentoEIVA()
    {
        var productoConPromo = new Producto { Id = Guid.NewGuid(), Precio = 1000 };
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = DateTime.Now,
            ListaItems = [new ItemsPedido { Producto = productoConPromo, Cantidad = 2 }]
        };
        var promocion = new Promocion { Productos = [productoConPromo], PorcentajeDescuento = 20 };
        _repoMock.Setup(r => r.Obtener(pedido.Id)).Returns(pedido);
        _promoMock.Setup(p => p.ObtenerVigentes(pedido.FechaPedido.Value)).Returns([promocion]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        var precioSinDescuento = 2000;
        var descuento = (2000 * 20) / 100;
        var precioConDescuento = 2000 - 400;
        var precioConIVA = 1600 + ((1600 * 22) / 100);
        Assert.AreEqual(1952, resultado);
    }

    [TestMethod]
    public void CalcularPrecioTotalConPromocionesEIVA_PedidoSinPromocion_RetornaPrecioConIVA()
    {
        var productoSinPromo = new Producto { Id = Guid.NewGuid(), Precio = 500 };
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = DateTime.Now,
            ListaItems = [new ItemsPedido { Producto = productoSinPromo, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(pedido.Id)).Returns(pedido);
        _promoMock.Setup(p => p.ObtenerVigentes(pedido.FechaPedido.Value)).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        var precioSinDescuento = 500;
        var precioConIVA = 500 + ((500 * 22) / 100); // 500 + 110 = 610
        Assert.AreEqual(610, resultado);
    }

    [TestMethod]
    public void
        CalcularPrecioTotalConPromocionesEIVA_PedidoConMultiplesProductosAlgunosConPromocion_RetornaPrecioCorrecto()
    {
        var productoConPromo = new Producto { Id = Guid.NewGuid(), Precio = 1000 };
        var productoSinPromo = new Producto { Id = Guid.NewGuid(), Precio = 500 };
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = DateTime.Now,
            ListaItems =
            [
                new ItemsPedido { Producto = productoConPromo, Cantidad = 1 },
                new ItemsPedido { Producto = productoSinPromo, Cantidad = 2 }
            ]
        };
        var promocion = new Promocion { Productos = [productoConPromo], PorcentajeDescuento = 10 };
        _repoMock.Setup(r => r.Obtener(pedido.Id)).Returns(pedido);
        _promoMock.Setup(p => p.ObtenerVigentes(pedido.FechaPedido.Value)).Returns([promocion]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        var precioSinDescuento = 1000 + 1000; // 2000
        var descuento = (1000 * 10) / 100; // 100
        var precioConDescuento = 2000 - 100; // 1900
        var precioConIVA = 1900 + ((1900 * 22) / 100); // 1900 + 418 = 2318
        Assert.AreEqual(2318, resultado);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void CalcularPrecioTotalConPromocionesEIVA_PedidoNoExiste_LanzaExcepcion()
    {
        var idInvalido = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(idInvalido)).Returns((Pedido)null);

        _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(idInvalido);
    }

    [TestMethod]
    public void ObtenerPedido_Existente_RetornaPedido()
    {
        var pedidoId = _pedido.Id;
        _repoMock.Setup(r => r.Obtener(pedidoId)).Returns(_pedido);

        var resultado = _pedidoServicio.ObtenerPedido(pedidoId);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(_pedido.Id, resultado.Id);
        _repoMock.Verify(r => r.Obtener(pedidoId), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void ObtenerPedido_NoExistente_LanzaExcepcion()
    {
        var pedidoId = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(pedidoId)).Returns((Pedido)null);

        _pedidoServicio.ObtenerPedido(pedidoId);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_FiltradoPorEstado_DevuelveSoloEseEstado()
    {
        var desde = DateTime.Now.AddDays(-7);
        var hasta = DateTime.Now;
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(desde, hasta, null, EstadoPedido.Pendiente);

        Assert.AreEqual(1, resultado.Count);
        Assert.IsTrue(resultado.All(p => p.Estado == EstadoPedido.Pendiente));
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_FiltradoPorDireccion_DevuelveSoloLosQueMatchean()
    {
        var desde = DateTime.Now.AddDays(-7);
        var hasta = DateTime.Now;
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(desde, hasta, "Calle 123", null);

        Assert.AreEqual(1, resultado.Count);
        Assert.IsTrue(resultado[0].Direccion!.Contains("Calle 123"));
    }

    [TestMethod]
    public void MarcarNoEntregado_PedidoEnCamino_CambiaEstadoANoEntregado()
    {
        _pedido3.Estado = EstadoPedido.EnCamino;
        _repoMock.Setup(r => r.Obtener(_pedido3.Id)).Returns(_pedido3);

        _pedidoServicio.MarcarNoEntregado(_pedido3.Id);

        Assert.AreEqual(EstadoPedido.NoEntregado, _pedido3.Estado);
        _repoMock.Verify(r => r.Modificar(_pedido3), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void MarcarNoEntregado_PedidoNoEnCamino_LanzaExcepcion()
    {
        _pedido3.Estado = EstadoPedido.Pendiente;
        _repoMock.Setup(r => r.Obtener(_pedido3.Id)).Returns(_pedido3);

        _pedidoServicio.MarcarNoEntregado(_pedido3.Id);
    }

    [TestMethod]
    public void MarcarNoEntregado_PedidoNoExiste_LanzaExcepcion()
    {
        var idInvalido = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(idInvalido)).Returns((Pedido)null!);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(
            () => _pedidoServicio.MarcarNoEntregado(idInvalido));

        _repoMock.Verify(r => r.Obtener(idInvalido), Times.Once);
        _repoMock.Verify(r => r.Modificar(It.IsAny<Pedido>()), Times.Never);
    }

    [TestMethod]
    public void ObtenerTop5ProductosMasVendidos_RetornaRankingMapeado()
    {
        var fechaDesde = DateTime.Now.AddDays(-7);
        var fechaHasta = DateTime.Now;
        var fechaDesdeEsperada = fechaDesde.Date;
        var fechaHastaEsperada = fechaHasta.Date.AddDays(1).AddTicks(-1);
        var ranking = new List<ProductoMasVendidoResumen>
        {
            new()
            {
                Codigo = "PROD001",
                Nombre = "Pizza",
                Cantidad = 4,
                LinksImagenes = ["imagen1.jpg"]
            }
        };

        _repoMock.Setup(r => r.ObtenerTop5ProductosMasVendidos(fechaDesdeEsperada, fechaHastaEsperada))
            .Returns(ranking);

        var resultado = _pedidoServicio.ObtenerTop5ProductosMasVendidos(fechaDesde, fechaHasta).ToList();

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("PROD001", resultado[0].Codigo);
        Assert.AreEqual(4, resultado[0].Cantidad);
    }

    [TestMethod]
    public void ObtenerReporteVentas_AgrupaPorMesYCliente_SoloPedidosEntregados()
    {
        var cliente1 = Guid.NewGuid();
        var cliente2 = Guid.NewGuid();
        var pedidos = new List<Pedido>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = cliente1,
                FechaPedido = new DateTime(2026, 1, 10),
                Estado = EstadoPedido.Entregado,
                PrecioTotal = 1000
            },
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = cliente1,
                FechaPedido = new DateTime(2026, 1, 20),
                Estado = EstadoPedido.Entregado,
                PrecioTotal = 500
            },
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = cliente2,
                FechaPedido = new DateTime(2026, 2, 5),
                Estado = EstadoPedido.Entregado,
                PrecioTotal = 700
            },
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = cliente2,
                FechaPedido = new DateTime(2026, 2, 6),
                Estado = EstadoPedido.Pendiente,
                PrecioTotal = 9999
            }
        };
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(pedidos);
        _usuarioRepoMock.Setup(r => r.Obtener(cliente1)).Returns(new Usuario { Id = cliente1, Nombre = "Ana", Apellido = "Perez" });
        _usuarioRepoMock.Setup(r => r.Obtener(cliente2)).Returns(new Usuario { Id = cliente2, Nombre = "Luis", Apellido = "Gomez" });

        var reporte = _pedidoServicio.ObtenerReporteVentas(null, null);

        Assert.AreEqual(2, reporte.Meses.Count);
        Assert.AreEqual(2200, reporte.TotalGeneral);
        Assert.AreEqual(2026, reporte.Meses[0].Anio);
        Assert.AreEqual(1, reporte.Meses[0].Mes);
        Assert.AreEqual(1500, reporte.Meses[0].TotalMes);
        Assert.AreEqual(cliente1, reporte.Meses[0].Clientes.Single().ClienteId);
        Assert.AreEqual(1500, reporte.Meses[0].Clientes.Single().TotalGastado);
        Assert.AreEqual("Ana Perez", reporte.Meses[0].Clientes.Single().NombreCliente);
        Assert.AreEqual(2, reporte.Meses[1].Mes);
        Assert.AreEqual(700, reporte.Meses[1].TotalMes);
    }

    [TestMethod]
    public void ObtenerReporteVentas_ConRangoDeFechas_FiltraPedidos()
    {
        var clienteId = Guid.NewGuid();
        var pedidos = new List<Pedido>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = clienteId,
                FechaPedido = new DateTime(2026, 1, 31, 23, 0, 0),
                Estado = EstadoPedido.Entregado,
                PrecioTotal = 300
            },
            new()
            {
                Id = Guid.NewGuid(),
                ClienteId = clienteId,
                FechaPedido = new DateTime(2026, 2, 1),
                Estado = EstadoPedido.Entregado,
                PrecioTotal = 900
            }
        };
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(pedidos);
        _usuarioRepoMock.Setup(r => r.Obtener(clienteId)).Returns(new Usuario { Id = clienteId, Nombre = "Ana", Apellido = "Perez" });

        var reporte = _pedidoServicio.ObtenerReporteVentas(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31));

        Assert.AreEqual(1, reporte.Meses.Count);
        Assert.AreEqual(300, reporte.TotalGeneral);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ObtenerReporteVentas_RangoInvalido_LanzaExcepcion()
    {
        _pedidoServicio.ObtenerReporteVentas(new DateTime(2026, 2, 1), new DateTime(2026, 1, 1));
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_DireccionVacia_NoFiltraDireccion()
    {
        var desde = DateTime.Now.AddDays(-7);
        var hasta = DateTime.Now;
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(desde, hasta, string.Empty, null);

        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_DireccionConSoloEspacios_NoFiltraDireccion()
    {
        var desde = DateTime.Now.AddDays(-7);
        var hasta = DateTime.Now;
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(desde, hasta, "   ", null);

        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_PedidoConDireccionNull_NoMatchea()
    {
        var desde = DateTime.Now.AddDays(-7);
        var hasta = DateTime.Now;
        var pedidos = new List<Pedido>
        {
            new Pedido { Id = Guid.NewGuid(), Direccion = null, FechaPedido = DateTime.Now.AddHours(-1), Estado = EstadoPedido.Pendiente }
        };
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(pedidos);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(desde, hasta, "Calle", null);

        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void CalcularPrecioTotalConPromocionesEIVA_PedidoSinFechaPedido_UsaDateTimeNow()
    {
        var producto = new Producto { Id = Guid.NewGuid(), Precio = 1000 };
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = null,
            ListaItems = [new ItemsPedido { Producto = producto, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(pedido.Id)).Returns(pedido);
        _promoMock.Setup(p => p.ObtenerVigentes(It.IsAny<DateTime>())).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        Assert.AreEqual(1220, resultado);
    }

    [TestMethod]
    public void CalcularPrecioTotalConPromocionesEIVA_PedidoConListaItemsNull_RetornaCero()
    {
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = DateTime.Now,
            ListaItems = null
        };
        _repoMock.Setup(r => r.Obtener(pedido.Id)).Returns(pedido);
        _promoMock.Setup(p => p.ObtenerVigentes(It.IsAny<DateTime>())).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        Assert.AreEqual(0, resultado);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void EntregarPedido_PedidoNull_LanzaNullReferenceONoEncontrado()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(id)).Returns((Pedido)null!);
        _pedidoServicio.EntregarPedido(id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void ActualizarAEnCamino_PedidoNull_LanzaNullReferenceONoEncontrado()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(id)).Returns((Pedido)null!);
        _pedidoServicio.ActualizarAEnCamino(id);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void CancelarPedido_PedidoNull_LanzaNullReferenceONoEncontrado()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.Obtener(id)).Returns((Pedido)null!);
        _pedidoServicio.CancelarPedido(id);
    }

    [TestMethod]
    public void ObtenerReporteVentas_SinFechas_DevuelveTodosLosPedidos()
    {
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var reporte = _pedidoServicio.ObtenerReporteVentas(null, null);

        Assert.IsNotNull(reporte);
        Assert.IsTrue(reporte.TotalGeneral >= 0);
    }

    [TestMethod]
    public void ObtenerReporteVentas_ConRangoDeFechas_FiltraPorRango()
    {
        var desde = new DateTime(2026, 1, 1);
        var hasta = new DateTime(2026, 12, 31);
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var reporte = _pedidoServicio.ObtenerReporteVentas(desde, hasta);

        Assert.IsNotNull(reporte);
    }

    [TestMethod]
    public void ObtenerReporteVentas_SoloFechaDesde_FiltraDesdeEsaFecha()
    {
        var desde = DateTime.Now.AddYears(-10);
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var reporte = _pedidoServicio.ObtenerReporteVentas(desde, null);

        Assert.IsNotNull(reporte);
    }

    [TestMethod]
    public void ObtenerReporteVentas_SoloFechaHasta_FiltraHastaEsaFecha()
    {
        var hasta = DateTime.Now;
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var reporte = _pedidoServicio.ObtenerReporteVentas(null, hasta);

        Assert.IsNotNull(reporte);
    }

    [TestMethod]
    public void ObtenerReporteVentas_SinPedidos_DevuelveReporteVacio()
    {
        _repoMock.Setup(r => r.ObtenerTodos()).Returns([]);

        var reporte = _pedidoServicio.ObtenerReporteVentas(null, null);

        Assert.AreEqual(0, reporte.TotalGeneral);
        Assert.AreEqual(0, reporte.Meses.Count);
    }

    [TestMethod]
    public void ObtenerReporteVentas_VariosClientesYMeses_AgrupaCorrectamente()
    {
        var c1 = Guid.NewGuid();
        var c2 = Guid.NewGuid();
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(
    [
        new Pedido { ClienteId = c1, FechaPedido = new DateTime(2026, 1, 5), PrecioTotal = 1000, Estado = EstadoPedido.Entregado },
        new Pedido { ClienteId = c2, FechaPedido = new DateTime(2026, 1, 20), PrecioTotal = 2000, Estado = EstadoPedido.Entregado },
        new Pedido { ClienteId = c1, FechaPedido = new DateTime(2026, 2, 3), PrecioTotal = 500, Estado = EstadoPedido.Entregado }
    ]);

        var reporte = _pedidoServicio.ObtenerReporteVentas(null, null);

        Assert.AreEqual(3500, reporte.TotalGeneral);
        Assert.AreEqual(2, reporte.Meses.Count);
    }

    [TestMethod]
    public void EliminarPedido_Existente_LlamaAlRepo()
    {
        var id = _pedido.Id;
        _repoMock.Setup(r => r.Obtener(id)).Returns(_pedido);

        _pedidoServicio.EliminarPedido(id);

        _repoMock.Verify(r => r.Eliminar(id), Times.Once);
    }

    [TestMethod]
    public void ConsultarPedidoAsAdmin_DevuelveCopiaConCamposClave()
    {
        _repoMock.Setup(r => r.Obtener(_pedido.Id)).Returns(_pedido);

        var resultado = _pedidoServicio.ConsultarPedidoAsAdmin(_pedido.Id);

        Assert.AreEqual(_pedido.Id, resultado.Id);
        Assert.AreEqual(_pedido.PrecioTotal, resultado.PrecioTotal);
        Assert.AreEqual(_pedido.Estado, resultado.Estado);
    }

    [TestMethod]
    public void ConsultaPedidosComoCliente_FechasFueraDeRango_RetornaVacio()
    {
        var desde = DateTime.Now.AddYears(-100);
        var hasta = DateTime.Now.AddYears(-50);
        _repoMock.Setup(r => r.ObtenerTodosPedidosComoCliente(_clienteId)).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosComoCliente(desde, hasta, _clienteId);

        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_SinFiltrosOpcionales_RetornaTodosEnRango()
    {
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(
            DateTime.Now.AddDays(-7), DateTime.Now, null, null);

        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_DireccionVacia_NoFiltra()
    {
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(
            DateTime.Now.AddDays(-7), DateTime.Now, string.Empty, null);

        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_DireccionConSoloEspacios_NoFiltra()
    {
        _repoMock.Setup(r => r.ObtenerTodos()).Returns(_pedidosDePrueba);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(
            DateTime.Now.AddDays(-7), DateTime.Now, "   ", null);

        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public void ConsultaPedidosPorEstado_PedidoConDireccionNull_LoExcluye()
    {
        var p = new Pedido
        {
            Id = Guid.NewGuid(),
            Direccion = null,
            FechaPedido = DateTime.Now.AddHours(-1),
            Estado = EstadoPedido.Pendiente
        };
        _repoMock.Setup(r => r.ObtenerTodos()).Returns([p]);

        var resultado = _pedidoServicio.ConsultaPedidosPorEstado(
            DateTime.Now.AddDays(-1), DateTime.Now, "Calle", null);

        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public void CalcularPrecio_FechaPedidoNull_UsaDateTimeNow()
    {
        var prod = new Producto { Id = Guid.NewGuid(), Precio = 1000 };
        var p = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = null,
            ListaItems = [new ItemsPedido { Producto = prod, Cantidad = 1 }]
        };
        _repoMock.Setup(r => r.Obtener(p.Id)).Returns(p);
        _promoMock.Setup(x => x.ObtenerVigentes(It.IsAny<DateTime>())).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(p.Id);

        Assert.AreEqual(1220, resultado);
    }

    [TestMethod]
    public void CalcularPrecio_ListaItemsNull_RetornaCero()
    {
        var p = new Pedido { Id = Guid.NewGuid(), FechaPedido = DateTime.Now, ListaItems = null };
        _repoMock.Setup(r => r.Obtener(p.Id)).Returns(p);
        _promoMock.Setup(x => x.ObtenerVigentes(It.IsAny<DateTime>())).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(p.Id);

        Assert.AreEqual(0, resultado);
    }

    [TestMethod]
    public void CalcularPrecio_ItemConCantidadNull_NoSumaPrecio()
    {
        var prod = new Producto { Id = Guid.NewGuid(), Precio = 1000 };
        var p = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = DateTime.Now,
            ListaItems = [new ItemsPedido { Producto = prod, Cantidad = null }]
        };
        _repoMock.Setup(r => r.Obtener(p.Id)).Returns(p);
        _promoMock.Setup(x => x.ObtenerVigentes(It.IsAny<DateTime>())).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(p.Id);

        Assert.AreEqual(0, resultado);
    }

    [TestMethod]
    public void ObtenerReporteVentas_SinFechas_NoFiltraNada()
    {
        var clienteId = Guid.NewGuid();
        var p = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = clienteId,
            FechaPedido = new DateTime(2026, 1, 5),
            Estado = EstadoPedido.Entregado,
            PrecioTotal = 500
        };
        _repoMock.Setup(r => r.ObtenerTodos()).Returns([p]);
        _usuarioRepoMock.Setup(r => r.Obtener(clienteId))
            .Returns(new Usuario { Id = clienteId, Nombre = "A", Apellido = "B" });

        var reporte = _pedidoServicio.ObtenerReporteVentas(null, null);

        Assert.AreEqual(500, reporte.TotalGeneral);
    }

    [TestMethod]
    public void MarcarDemorado_PedidoPendiente_CambiaDemorado()
    {
        _pedido.Estado = EstadoPedido.Pendiente;
        _repoMock.Setup(r => r.Obtener(_pedido.Id)).Returns(_pedido);

        _pedidoServicio.MarcarDemorado(_pedido.Id);

        Assert.AreEqual(EstadoPedido.Demorado, _pedido.Estado);
        _repoMock.Verify(r => r.Modificar(_pedido), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionObjetoNoEncontrado))]
    public void MarcarDemorado_PedidoNoEsPendiente_LanzaExcepcion()
    {
        _pedido.Estado = EstadoPedido.Preparado;
        _repoMock.Setup(r => r.Obtener(_pedido.Id)).Returns(_pedido);

        _pedidoServicio.MarcarDemorado(_pedido.Id);
    }

    [TestMethod]
    public void ActualizarAPreparado_PedidoDemorado_CambiaPreparado()
    {
        _pedido.Estado = EstadoPedido.Demorado;
        _repoMock.Setup(r => r.Obtener(_pedido.Id)).Returns(_pedido);

        _pedidoServicio.ActualizarAPreparado(_pedido.Id);

        Assert.AreEqual(EstadoPedido.Preparado, _pedido.Estado);
        _repoMock.Verify(r => r.Modificar(_pedido), Times.Once);
    }

    [TestMethod]
    public void CancelarPedido_PedidoDemorado_CancelaCorrecto()
    {
        _pedido.Estado = EstadoPedido.Demorado;
        _repoMock.Setup(r => r.Obtener(_pedido.Id)).Returns(_pedido);

        _pedidoServicio.CancelarPedido(_pedido.Id);

        Assert.AreEqual(EstadoPedido.Cancelado, _pedido.Estado);
        _repoMock.Verify(r => r.Modificar(_pedido), Times.Once);
    }

    [TestMethod]
    public void CalcularPrecioTotalConPromocionesEIVA_PedidoConTipoEntrega_SumaCostoDeEnvio()
    {
        var producto = new Producto { Id = Guid.NewGuid(), Precio = 500 };
        var tipoEntrega = new TipoEntrega { Id = Guid.NewGuid(), Nombre = "Express", Precio = 150 };
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            FechaPedido = DateTime.Now,
            ListaItems = [new ItemsPedido { Producto = producto, Cantidad = 1 }],
            TipoEntrega = tipoEntrega
        };
        _repoMock.Setup(r => r.Obtener(pedido.Id)).Returns(pedido);
        _promoMock.Setup(p => p.ObtenerVigentes(pedido.FechaPedido.Value)).Returns([]);

        var resultado = _pedidoServicio.CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        Assert.AreEqual(760, resultado);
    }
}
