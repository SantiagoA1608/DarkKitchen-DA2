using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Dominio.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class PedidoRepositorioTest
{
    private AppDbContext _context = null!;
    private PedidoRepositorio _repositorioPedido = null!;
    private TipoEntrega _tp = null!;
    [TestInitialize]
    public void Initialize()
    {
        _context = CreateDbContext(Guid.NewGuid().ToString());
        _repositorioPedido = new PedidoRepositorio(_context);
        _tp = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "24hs", Precio = 100, };
    }

    private AppDbContext CreateDbContext(string nombreDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(nombreDb).Options;
        return new AppDbContext(options);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarPedido_SeAgregaCorrectamente()
    {
        var pedido = new Pedido() { PrecioTotal = 1000, Id = Guid.NewGuid(), Direccion = "Avenida Principal 123, Montevideo", FechaPedido = DateTime.Now, Estado = EstadoPedido.Pendiente, TipoEntrega = _tp };
        _repositorioPedido.Agregar(pedido);
        Pedido pedidoEnDb = _context.Set<Pedido>().Find(pedido.Id);
        Assert.AreEqual(pedidoEnDb.Id, pedido.Id);
    }

    [TestMethod]
    public void ObtenerPedido_SeObtenerCorrectamente()
    {
        var pedido = new Pedido() { PrecioTotal = 1000, Id = Guid.NewGuid(), Direccion = "Avenida Principal 123, Montevideo", FechaPedido = DateTime.Now, Estado = EstadoPedido.Pendiente, TipoEntrega = _tp };
        _repositorioPedido.Agregar(pedido);
        Pedido pedidoEnDb = _repositorioPedido.Obtener(pedido.Id);
        Assert.AreEqual(pedidoEnDb.Id, pedido.Id);
    }

    [TestMethod]
    public void ObtenerTodos_SeObtienenTodosCorrectamente()
    {
        var pedido1 = new Pedido() { PrecioTotal = 1000, Id = Guid.NewGuid(), Direccion = "Avenida Principal 123, Montevideo", FechaPedido = DateTime.Now, Estado = EstadoPedido.Pendiente, TipoEntrega = _tp };
        var pedido2 = new Pedido() { PrecioTotal = 1000, Id = Guid.NewGuid(), Direccion = "Avenida Principal 123, Montevideo", FechaPedido = DateTime.Now, Estado = EstadoPedido.Pendiente, TipoEntrega = _tp };
        _repositorioPedido.Agregar(pedido1);
        _repositorioPedido.Agregar(pedido2);
        var pedidosEnDb = _repositorioPedido.ObtenerTodos().ToList();
        Assert.AreEqual(2, pedidosEnDb.Count);
        Assert.IsTrue(pedidosEnDb.Any(p => p.Id == pedido1.Id));
        Assert.IsTrue(pedidosEnDb.Any(p => p.Id == pedido2.Id));
    }

    [TestMethod]
    public void ModificarPedido_SeModificaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@example.com",
            Telefono = "099123456",
            Contrasena = "Pass123!",
            Rol = RolUsuario.Cliente
        };
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();

        var pedidoInicial = new Pedido
        {
            Id = Guid.NewGuid(),
            Direccion = "Avenida Principal 123",
            ClienteId = usuario.Id,
            FechaPedido = DateTime.Now,
            PrecioTotal = 1000,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tp,
        };
        _repositorioPedido.Agregar(pedidoInicial);

        var pedidoModificado = new Pedido
        {
            Id = pedidoInicial.Id,  // Mismo ID
            Direccion = "Calle Secundaria 456",
            ClienteId = usuario.Id,
            FechaPedido = DateTime.Now,
            PrecioTotal = 1500,
            Estado = EstadoPedido.Preparado,
            TipoEntrega = _tp,
        };
        _repositorioPedido.Modificar(pedidoModificado);

        var pedidoEnDb = _repositorioPedido.Obtener(pedidoInicial.Id);
        Assert.IsNotNull(pedidoEnDb);
        Assert.AreEqual("Calle Secundaria 456", pedidoEnDb.Direccion);
        Assert.AreEqual(1500, pedidoEnDb.PrecioTotal);
        Assert.AreEqual(EstadoPedido.Preparado, pedidoEnDb.Estado);
        Assert.AreEqual(pedidoModificado.TipoEntrega, pedidoEnDb.TipoEntrega);
    }

    [TestMethod]
    public void ModificarPedido_TipoEntregaNull_SeModificaCorrectamenteConTipoEntregaNull()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan.perez.null@example.com",
            Telefono = "099123456",
            Contrasena = "Pass123!",
            Rol = RolUsuario.Cliente
        };
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();

        var pedidoInicial = new Pedido
        {
            Id = Guid.NewGuid(),
            Direccion = "Avenida Principal 123",
            ClienteId = usuario.Id,
            FechaPedido = DateTime.Now,
            PrecioTotal = 1000,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tp,
        };
        _repositorioPedido.Agregar(pedidoInicial);

        var pedidoModificado = new Pedido
        {
            Id = pedidoInicial.Id,
            Direccion = "Calle Secundaria 456",
            ClienteId = usuario.Id,
            FechaPedido = DateTime.Now,
            PrecioTotal = 1500,
            Estado = EstadoPedido.Preparado,
            TipoEntrega = null,
        };
        _repositorioPedido.Modificar(pedidoModificado);

        var pedidoEnDb = _repositorioPedido.Obtener(pedidoInicial.Id);
        Assert.IsNotNull(pedidoEnDb);
        Assert.IsNull(pedidoEnDb.TipoEntrega);
        Assert.IsNull(pedidoEnDb.TipoEntregaId);
    }

    [TestMethod]
    public void ModificarPedido_PedidoNoExiste_NoLanzaExcepcion()
    {
        var pedidoInexistente = new Pedido
        {
            Id = Guid.NewGuid(),
            Direccion = "Calle Inexistente",
            PrecioTotal = 100,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tp,
        };

        _repositorioPedido.Modificar(pedidoInexistente);

        var pedidoEnDb = _repositorioPedido.Obtener(pedidoInexistente.Id);
        Assert.IsNull(pedidoEnDb);
    }

    [TestMethod]
    public void EliminarPedido_SeEliminarCorrectamente()
    {
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            Direccion = "Avenida Principal 123, Montevideo",
            FechaPedido = DateTime.Now,
            PrecioTotal = 1000,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tp,
        };
        _repositorioPedido.Agregar(pedido);

        _repositorioPedido.Eliminar(pedido.Id);

        var pedidoEnDb = _repositorioPedido.Obtener(pedido.Id);
        Assert.IsNull(pedidoEnDb);
    }

    [TestMethod]
    public void ObtenerPedidosDeUsuario_NoLanzaExcepcion()
    {
        var pedido1 = new Pedido()
        {
            Id = Guid.NewGuid(),
            ClienteId = Guid.NewGuid(),
            Direccion = "Avenida Principal 123, Montevideo",
            FechaPedido = DateTime.Now,
            PrecioTotal = 1000,
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tp,
        };
        var pedido2 = new Pedido() { Id = Guid.NewGuid(), ClienteId = pedido1.ClienteId, PrecioTotal = 1000 };
        _repositorioPedido.Agregar(pedido2);
        _repositorioPedido.Agregar(pedido1);
        var listaPedidos = _repositorioPedido.ObtenerTodosPedidosComoCliente(pedido1.ClienteId.Value).ToList();
        Assert.AreEqual(2, listaPedidos.Count);
    }

    [TestMethod]
    public void ObtenerTop5ProductosMasVendidos_RetornaProductosOrdenadosPorCantidad()
    {
        var producto1 = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "PROD1",
            Nombre = "Pizza muzzarella",
            Descripcion = "Pizza con salsa y muzzarella",
            Precio = 500,
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["pizza.jpg"]
        };
        var producto2 = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "PROD2",
            Nombre = "Milanesa completa",
            Descripcion = "Milanesa con fritas y huevo",
            Precio = 650,
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["milanesa.jpg"]
        };
        _context.Productos.AddRange(producto1, producto2);

        var pedido1 = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = Guid.NewGuid(),
            FechaPedido = DateTime.Today.AddDays(-2),
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tp,
            ListaItems =
            [
                new ItemsPedido { Id = Guid.NewGuid(), Producto = producto1, ProductoId = producto1.Id, Cantidad = 2 },
                new ItemsPedido { Id = Guid.NewGuid(), Producto = producto2, ProductoId = producto2.Id, Cantidad = 1 }
            ]
        };
        var pedido2 = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = Guid.NewGuid(),
            FechaPedido = DateTime.Today.AddDays(-1),
            Estado = EstadoPedido.Entregado,
            TipoEntrega = _tp,
            ListaItems =
            [
                new ItemsPedido { Id = Guid.NewGuid(), Producto = producto1, ProductoId = producto1.Id, Cantidad = 3 }
            ]
        };
        var pedidoPendiente = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteId = Guid.NewGuid(),
            FechaPedido = DateTime.Today.AddDays(-1),
            Estado = EstadoPedido.Pendiente,
            TipoEntrega = _tp,
            ListaItems =
            [
                new ItemsPedido { Id = Guid.NewGuid(), Producto = producto2, ProductoId = producto2.Id, Cantidad = 10 }
            ]
        };

        _repositorioPedido.Agregar(pedido1);
        _repositorioPedido.Agregar(pedido2);
        _repositorioPedido.Agregar(pedidoPendiente);

        var resultado = _repositorioPedido
            .ObtenerTop5ProductosMasVendidos(DateTime.Today.AddDays(-3), DateTime.Today)
            .ToList();

        Assert.AreEqual(2, resultado.Count);
        Assert.AreEqual("PROD1", resultado[0].Codigo);
        Assert.AreEqual(5, resultado[0].Cantidad);
        Assert.AreEqual("pizza.jpg", resultado[0].LinksImagenes!.Single());
        Assert.AreEqual("PROD2", resultado[1].Codigo);
        Assert.AreEqual(1, resultado[1].Cantidad);
    }
}
