using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Dominio.Excepciones;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class TipoEntregaRespositorioTest
{
    private AppDbContext _context = null!;
    private TipoEntregaRepositorio _tipoEntregaRepositorio = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _context = CreateDbContext("TipoEntregaRespositorioTest");
        _tipoEntregaRepositorio = new TipoEntregaRepositorio(_context);
    }

    private AppDbContext CreateDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(connectionString)
            .Options;
        return new AppDbContext(options);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarTipoEntrega_SeAgregaCorrectamente()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        _tipoEntregaRepositorio.Agregar(tipoEntrega);
        TipoEntrega tipoEntregaEnDb = _context.Set<TipoEntrega>().Find(tipoEntrega.Id);
        Assert.AreEqual(tipoEntregaEnDb.Id, tipoEntrega.Id);
    }

    [TestMethod]
    public void ObtenerTipoEntrega_SeObtenerCorrectamente()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        _tipoEntregaRepositorio.Agregar(tipoEntrega);
        TipoEntrega teObtenido = _tipoEntregaRepositorio.Obtener(tipoEntrega.Id);
        Assert.AreEqual(tipoEntrega.Id, teObtenido.Id);
    }

    [TestMethod]
    public void ObtenerTodos_SeObtienenTodosCorrectamente()
    {
        var tipoEntrega1 = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        var tipoEntrega2 = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs2", Precio = 100 };
        _tipoEntregaRepositorio.Agregar(tipoEntrega1);
        _tipoEntregaRepositorio.Agregar(tipoEntrega2);
        var tiposDeEntrega = _tipoEntregaRepositorio.ObtenerTodos().ToList();
        Assert.AreEqual(2, tiposDeEntrega.Count);
        Assert.IsTrue(tiposDeEntrega.Any(te => te.Id == tipoEntrega1.Id));
        Assert.IsTrue(tiposDeEntrega.Any(te => te.Id == tipoEntrega2.Id));
    }

    [TestMethod]
    public void ModificarTipoEntrega_SeModificaCorrectamente()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        _tipoEntregaRepositorio.Agregar(tipoEntrega);
        var tipoEntregaEditado = new TipoEntrega() { Id = tipoEntrega.Id, Nombre = "Entrega 48hs", Precio = 150 };
        _tipoEntregaRepositorio.Modificar(tipoEntregaEditado);
        var tipoEntregaEnDb = _tipoEntregaRepositorio.Obtener(tipoEntrega.Id);
        Assert.IsNotNull(tipoEntregaEnDb);
        Assert.AreEqual(tipoEntregaEditado.Id, tipoEntregaEnDb.Id);
        Assert.AreEqual(tipoEntregaEditado.Nombre, tipoEntregaEnDb.Nombre);
        Assert.AreEqual(tipoEntregaEditado.Precio, tipoEntregaEnDb.Precio);
    }

    [TestMethod]
    public void EliminarTipoEntrega_SeEliminaCorrectamente()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        _tipoEntregaRepositorio.Agregar(tipoEntrega);
        _tipoEntregaRepositorio.Eliminar(tipoEntrega);
        var tipoEntregaEnDb = _tipoEntregaRepositorio.Obtener(tipoEntrega.Id);
        Assert.IsNull(tipoEntregaEnDb);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void EliminarTipoEntrega_NoLaEncuentra_LanzaExcepcion()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        _tipoEntregaRepositorio.Eliminar(tipoEntrega);
    }

    [TestMethod]
    public void ObtenerPorNombre_SeObtienenNombreCorrectamente()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega 24hs", Precio = 100 };
        _tipoEntregaRepositorio.Agregar(tipoEntrega);
        var tipoEntregaEnDb = _tipoEntregaRepositorio.ObtenerPorNombre(tipoEntrega.Nombre);
        Assert.IsNotNull(tipoEntregaEnDb);
        Assert.AreEqual(tipoEntrega.Nombre, tipoEntregaEnDb.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void ModificarNoEncuentra_LanzaExcepcion()
    {
        var tipoEntrega = new TipoEntrega() { Id = Guid.NewGuid(), Nombre = "Entrega", Precio = 100 };
        _tipoEntregaRepositorio.Modificar(tipoEntrega);
    }
}
