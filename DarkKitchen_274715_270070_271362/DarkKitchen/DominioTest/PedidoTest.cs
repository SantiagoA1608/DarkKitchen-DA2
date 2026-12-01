using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;

namespace DominioTest;

[TestClass]
public class PedidoTest
{
    private Producto? p2;
    private Producto? p;
    private Usuario? u;
    private ItemsPedido? i;
    private List<ItemsPedido>? lp;
    private TipoEntrega? tp;

    [TestInitialize]
    public void Iniciar()
    {
        tp = new TipoEntrega();
        p = new Producto
        {
            Nombre = "Nombre valido",
            Codigo = "ABC123",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
            Precio = 1000,
        };
        p2 = new Producto
        {
            Nombre = "Nombre valido",
            Codigo = "ABC133",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
            Precio = 2000,
        };
        u = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };
        i = new ItemsPedido { Producto = p, Cantidad = 1 };
        lp = [i];
    }

    [TestMethod]
    public void ValidarDireccion_DireccionValida_NoLanzaExcepcion()
    {
        var pedido = new Pedido { Direccion = "Rodo 3123 301" };
        pedido.ValidarDireccion();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ValidarDireccion_DireccionInvalidaFormatoIncorrecto_LanzaExcepcion()
    {
        var pedido = new Pedido { Direccion = "Rodo" };
        pedido.ValidarDireccion();
    }

    [TestMethod]
    public void ValidarListaProductos_ListaDeProductosValida_NoLanzaExcepcion()
    {
        var pedido = new Pedido
        {
            Direccion = "Rodo 3123 301",
            ListaItems = [new ItemsPedido { Producto = p, Cantidad = 1 }]
        };
        pedido.ValidarListaItems();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ValidarProductos_SinItems_LanzaExcepcion()
    {
        var pedido = new Pedido();

        pedido.ValidarListaItems();
    }

    [TestMethod]
    public void ValidarUsuarioCliente_ClienteValido_NoLanzaExcepcion()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };
        var pedido = new Pedido() { ClienteId = usuario.Id, };

        pedido.ValidarCliente();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ValidarUsuarioCliente_ClienteInvalido_LanzaExcepcion()
    {
        var pedido = new Pedido();
        pedido.ClienteId = null;
        pedido.ValidarCliente();
    }

    [TestMethod]
    public void ValidarFechaPedido_FechaValida_NoLanzaExcepcion()
    {
        var pedido = new Pedido() { FechaPedido = DateTime.Now, };
        pedido.ValidarFechaPedido();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ValdiarFechaPedido_FechaPasada_LanzaExcepcion()
    {
        var pedido = new Pedido() { FechaPedido = DateTime.Now.AddDays(-1), };
        pedido.ValidarFechaPedido();
    }

    [TestMethod]
    public void CalcularPrecioTotal_PedidoConVariosItems_CalculaCorrectamente()
    {
        var pedido = new Pedido { ListaItems = lp };

        var precioTotal = pedido.CalcularPrecio();
        Assert.AreEqual(1000, precioTotal);
    }

    [TestMethod]
    public void EstadoPedido_EstadoCorrecto_NoLanzaExcepcion()
    {
        var pedido = new Pedido();
        pedido.Estado = EstadoPedido.Pendiente;

        pedido.ValidarEstado();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ValidarEstado_EstadoInvalido_LanzaExcepcion()
    {
        var pedido = new Pedido();
        pedido.Estado = (EstadoPedido)999;
        pedido.ValidarEstado();
    }

    [TestMethod]
    public void ValidarTipoDeEntrega_TipoValido_NoLanzaExcepcion()
    {
        var pedido = new Pedido();
        pedido.TipoEntrega = tp;
        pedido.ValidarTipoEntrega();
    }

    [TestMethod]
    public void Id_GetSet_FuncionaCorrectamente()
    {
        var pedido = new Pedido();
        var guidEsperado = Guid.NewGuid();

        pedido.Id = guidEsperado;
        var guidObtenido = pedido.Id;

        Assert.AreEqual(guidEsperado, guidObtenido);
    }

    [TestMethod]
    public void ListaPromociones_ValidarListaPromociones_NoLanzaExcepcion()
    {
        var pedido = new Pedido();
        pedido.ListaPromocionesAplicadas = [];
        pedido.ValidarListaPromociones();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionPedidoInvalido))]
    public void ListaPromociones_TieneQueExistir_LanzaExcepcion()
    {
        var pedido = new Pedido();
        pedido.ListaPromocionesAplicadas = null;
        pedido.ValidarListaPromociones();
    }

    [TestMethod]
    public void ValidarDireccion_SinApto_NoLanzaExcepcion()
    {
        var pedido = new Pedido { Direccion = "Rodo 3123" };
        pedido.ValidarDireccion();
    }
}
