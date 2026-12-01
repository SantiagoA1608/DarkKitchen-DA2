using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class PromocionRepositorioTests
{
    private AppDbContext _context = null!;
    private PromocionRepositorio _repositorioPromocion = null!;
    private Promocion _promocion = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _context = CreateDbContext(Guid.NewGuid().ToString());
        _repositorioPromocion = new PromocionRepositorio(_context);
        _promocion = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Black Friday",
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30),
            PorcentajeDescuento = 10
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarPromocion_SeAgregaCorrectamente()
    {
        _repositorioPromocion.Agregar(_promocion);

        Promocion? promocionEnDb = _context.Set<Promocion>().Find(_promocion.Id);
        Assert.IsNotNull(promocionEnDb);
        Assert.AreEqual(_promocion.Nombre, promocionEnDb.Nombre);
    }

    [TestMethod]
    public void ObtenerPromocion_PromocionExistente_SeObtieneCorrectamente()
    {
        _repositorioPromocion.Agregar(_promocion);

        Promocion? promocionEnDb = _repositorioPromocion.Obtener(_promocion.Id);

        Assert.IsNotNull(promocionEnDb);
        Assert.AreEqual(_promocion.Id, promocionEnDb.Id);
        Assert.AreEqual(_promocion.Nombre, promocionEnDb.Nombre);
    }

    [TestMethod]
    public void ObtenerPromocion_PromocionNoExiste_DevuelveNull()
    {
        var idInexistente = Guid.NewGuid();

        Promocion? promocionEnDb = _repositorioPromocion.Obtener(idInexistente);

        Assert.IsNull(promocionEnDb);
    }

    [TestMethod]
    public void ObtenerTodos_DosPromociones_SeObtieneTodas()
    {
        var otraPromocion = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Semana de Turismo",
            FechaDesde = new DateTime(2026, 3, 29),
            FechaHasta = new DateTime(2026, 4, 4),
            PorcentajeDescuento = 15
        };
        _repositorioPromocion.Agregar(_promocion);
        _repositorioPromocion.Agregar(otraPromocion);

        var promociones = _repositorioPromocion.ObtenerTodos().ToList();

        Assert.AreEqual(2, promociones.Count);
        CollectionAssert.Contains(promociones, _promocion);
        CollectionAssert.Contains(promociones, otraPromocion);
    }

    [TestMethod]
    public void ObtenerVigentes_FechaEntrePeriodo_RetornaPromocionVigente()
    {
        var promocionVencida = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Promo Vencida",
            FechaDesde = new DateTime(2025, 1, 1),
            FechaHasta = new DateTime(2025, 1, 10),
            PorcentajeDescuento = 5
        };
        _repositorioPromocion.Agregar(_promocion);
        _repositorioPromocion.Agregar(promocionVencida);

        var vigentes = _repositorioPromocion.ObtenerVigentes(new DateTime(2026, 1, 27)).ToList();

        Assert.AreEqual(1, vigentes.Count);
        CollectionAssert.Contains(vigentes, _promocion);
    }

    [TestMethod]
    public void ObtenerVigentes_SinPromocionesVigentes_RetornaListaVacia()
    {
        _repositorioPromocion.Agregar(_promocion);

        var vigentes = _repositorioPromocion.ObtenerVigentes(new DateTime(2026, 2, 1)).ToList();

        Assert.AreEqual(0, vigentes.Count);
    }

    [TestMethod]
    public void ModificarPromocion_PromocionExistente_SeModificaCorrectamente()
    {
        _repositorioPromocion.Agregar(_promocion);
        var promocionModificada = new Promocion
        {
            Id = _promocion.Id,
            Nombre = "Black Friday Modificado",
            FechaDesde = new DateTime(2026, 1, 20),
            FechaHasta = new DateTime(2026, 2, 1),
            PorcentajeDescuento = 20
        };

        _repositorioPromocion.Modificar(promocionModificada);
        Promocion? promocionEnDb = _repositorioPromocion.Obtener(_promocion.Id);

        Assert.IsNotNull(promocionEnDb);
        Assert.AreEqual("Black Friday Modificado", promocionEnDb.Nombre);
        Assert.AreEqual(20, promocionEnDb.PorcentajeDescuento);
    }

    [TestMethod]
    public void ModificarPromocion_PromocionNoExiste_NoLanzaExcepcion()
    {
        var promocionInexistente = new Promocion
        {
            Id = Guid.NewGuid(),
            Nombre = "Inexistente",
            FechaDesde = new DateTime(2026, 1, 1),
            FechaHasta = new DateTime(2026, 1, 10),
            PorcentajeDescuento = 5
        };

        _repositorioPromocion.Modificar(promocionInexistente);
    }

    [TestMethod]
    public void AgregarProducto_SeAsociaCorrectamente()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Milanesa napolitana",
            Codigo = "PROD01",
            Descripcion = "Milanesa napolitana con salsa y queso derretido",
            Precio = 500,
            EstadoActivo = true,
            LinksImagenes = ["imagen1.jpg"]
        };
        _context.Productos.Add(producto);
        _context.SaveChanges();
        _repositorioPromocion.Agregar(_promocion);

        _repositorioPromocion.AgregarProducto(_promocion.Id, producto.Id);
        Promocion? promocionEnDb = _repositorioPromocion.Obtener(_promocion.Id);

        Assert.IsNotNull(promocionEnDb);
        Assert.AreEqual(1, promocionEnDb.Productos.Count);
    }

    [TestMethod]
    public void QuitarProducto_SeDesasociaCorrectamente()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Milanesa napolitana",
            Codigo = "PROD01",
            Descripcion = "Milanesa napolitana con salsa y queso derretido",
            Precio = 500,
            EstadoActivo = true,
            LinksImagenes = ["imagen1.jpg"]
        };
        _context.Productos.Add(producto);
        _context.SaveChanges();
        _repositorioPromocion.Agregar(_promocion);
        _repositorioPromocion.AgregarProducto(_promocion.Id, producto.Id);

        _repositorioPromocion.QuitarProducto(_promocion.Id, producto.Id);
        Promocion? promocionEnDb = _repositorioPromocion.Obtener(_promocion.Id);

        Assert.IsNotNull(promocionEnDb);
        Assert.AreEqual(0, promocionEnDb.Productos.Count);
    }

    [TestMethod]
    public void AgregarProducto_PromocionNoExiste_NoLanzaExcepcion()
    {
        var promocionInexistente = Guid.NewGuid();
        var productoInexistente = Guid.NewGuid();

        _repositorioPromocion.AgregarProducto(promocionInexistente, productoInexistente);
    }

    [TestMethod]
    public void AgregarProducto_ProductoNoExiste_NoLanzaExcepcion()
    {
        _repositorioPromocion.Agregar(_promocion);
        var productoInexistente = Guid.NewGuid();

        _repositorioPromocion.AgregarProducto(_promocion.Id, productoInexistente);
    }

    [TestMethod]
    public void QuitarProducto_PromocionNoExiste_NoLanzaExcepcion()
    {
        var promocionInexistente = Guid.NewGuid();
        var productoInexistente = Guid.NewGuid();

        _repositorioPromocion.QuitarProducto(promocionInexistente, productoInexistente);
    }

    [TestMethod]
    public void QuitarProducto_ProductoNoEstaAsociado_NoLanzaExcepcion()
    {
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Milanesa napolitana",
            Codigo = "PROD01",
            Descripcion = "Milanesa napolitana con salsa y queso derretido",
            Precio = 500,
            EstadoActivo = true,
            LinksImagenes = ["imagen1.jpg"]
        };
        _context.Productos.Add(producto);
        _context.SaveChanges();
        _repositorioPromocion.Agregar(_promocion);

        _repositorioPromocion.QuitarProducto(_promocion.Id, producto.Id);
    }

    private AppDbContext CreateDbContext(string nombreDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(nombreDb).Options;
        return new AppDbContext(options);
    }
}
