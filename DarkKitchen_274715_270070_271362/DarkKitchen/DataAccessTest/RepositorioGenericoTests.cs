using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Dominio.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class RepositorioGenericoTests
{
    private AppDbContext _context = null!;
    private Repositorio<Producto> _repositorio = null!;
    private Producto _producto = null!;

    [TestInitialize]
    public void Initialize()
    {
        _context = CreateDbContext("RepositorioGenericoTests");
        _repositorio = new Repositorio<Producto>(_context);
        _producto = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "PROD01",
            Nombre = "Milanesa napolitana",
            Descripcion = "Milanesa napolitana con salsa y queso derretido",
            Precio = 500,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Parrilla,
            LinksImagenes = ["imagen1.jpg"],
            EstadoActivo = true
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarEntidad_SeAgregaCorrectamente()
    {
        _repositorio.Agregar(_producto);

        Producto? productoEnDb = _context.Set<Producto>().Find(_producto.Id);
        Assert.IsNotNull(productoEnDb);
        Assert.AreEqual(_producto.Nombre, productoEnDb.Nombre);
    }

    [TestMethod]
    public void ObtenerEntidad_EntidadExistente_SeObtieneCorrectamente()
    {
        _repositorio.Agregar(_producto);

        Producto? resultado = _repositorio.Obtener(_producto.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(_producto.Id, resultado.Id);
    }

    [TestMethod]
    public void ObtenerEntidad_EntidadInexistente_DevuelveNull()
    {
        var idInexistente = Guid.NewGuid();

        Producto? resultado = _repositorio.Obtener(idInexistente);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ObtenerTodos_DosEntidades_SeObtienenTodas()
    {
        var producto2 = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "PROD02",
            Nombre = "Producto 2",
            Descripcion = "Descripción del producto 2",
            Precio = 600,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Parrilla,
            LinksImagenes = ["imagen1.jpg"],
            EstadoActivo = true
        };
        _repositorio.Agregar(_producto);
        _repositorio.Agregar(producto2);

        var resultado = _repositorio.ObtenerTodos().ToList();

        Assert.AreEqual(2, resultado.Count);
        CollectionAssert.Contains(resultado, _producto);
        CollectionAssert.Contains(resultado, producto2);
    }

    [TestMethod]
    public void ModificarEntidad_EntidadExistente_SeModificaCorrectamente()
    {
        _repositorio.Agregar(_producto);
        var productoModificado = new Producto
        {
            Id = _producto.Id,
            Codigo = "PROD99",
            Nombre = "Producto modificado",
            Descripcion = "Descripción del producto 2",
            Precio = 750,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Parrilla,
            LinksImagenes = ["imagen1.jpg"],
            EstadoActivo = true
        };

        _repositorio.Modificar(productoModificado);

        Producto? productoEnDb = _repositorio.Obtener(_producto.Id);
        Assert.IsNotNull(productoEnDb);
        Assert.AreEqual("Producto modificado", productoEnDb.Nombre);
        Assert.AreEqual(750, productoEnDb.Precio);
        Assert.AreEqual("PROD99", productoEnDb.Codigo);
    }

    [TestMethod]
    public void ModificarEntidad_EntidadInexistente_NoLanzaExcepcion()
    {
        var productoInexistente = new Producto
        {
            Id = Guid.NewGuid(),
            Codigo = "PROD37",
            Nombre = "Producto inexistente",
            Descripcion = "Descripción del producto inexistente",
            Precio = 600,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Parrilla,
            LinksImagenes = ["imagen1.jpg"],
            EstadoActivo = true
        };

        _repositorio.Modificar(productoInexistente);
    }

    [TestMethod]
    public void EliminarEntidad_EntidadExistente_SeEliminaCorrectamente()
    {
        _repositorio.Agregar(_producto);

        _repositorio.Eliminar(_producto.Id);

        Producto? productoEnDb = _repositorio.Obtener(_producto.Id);
        Assert.IsNull(productoEnDb);
    }

    [TestMethod]
    public void EliminarEntidad_EntidadInexistente_NoLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();

        _repositorio.Eliminar(idInexistente);
    }

    private AppDbContext CreateDbContext(string nombreDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(nombreDb).Options;
        return new AppDbContext(options);
    }

    [TestMethod]
    public void ModificarEntidad_EntidadSinClave_NoLanzaExcepcion()
    {
        var context = CreateDbContext("RepositorioGenericoTests_SinClave");
        var repositorio = new Repositorio<EntidadSinClave>(context);
        var entidad = new EntidadSinClave { Nombre = "Prueba" };

        repositorio.Modificar(entidad);
    }
}

public class EntidadSinClave
{
    public string? Nombre { get; set; }
}
