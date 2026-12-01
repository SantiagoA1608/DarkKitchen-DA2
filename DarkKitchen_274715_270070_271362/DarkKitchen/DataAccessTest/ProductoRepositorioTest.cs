using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Dominio.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class ProductoRepositorioTest
{
    private AppDbContext _context = null!;
    private ProductoRepositorio _repositorioProducto = null!;
    private Producto _producto = null!;

    [TestInitialize]
    public void Initialize()
    {
        _context = CreateDbContext(Guid.NewGuid().ToString());
        _repositorioProducto = new ProductoRepositorio(_context);
        _producto = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Producto de prueba",
            Codigo = "PRUEBA123",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres",
            Precio = 100,
            LineaProducto = "Linea de prueba",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["http://example.com/imagen1.jpg"],
            EstadoActivo = true
        };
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
    public void AgregarProducto_SeAgregaCorrectamente()
    {
        _repositorioProducto.Agregar(_producto);
        Producto pedidoEnDb = _context.Set<Producto>().Find(_producto.Id);
        Assert.AreEqual(pedidoEnDb.Nombre, _producto.Nombre);
    }

    [TestMethod]
    public void ObtenerProducto_SeObtenerCorrectamente()
    {
        _repositorioProducto.Agregar(_producto);
        Producto productoEnDb = _repositorioProducto.Obtener(_producto.Id);
        Assert.AreEqual(productoEnDb.Nombre, _producto.Nombre);
    }

    [TestMethod]
    public void ObtenerTodos_SeObtienenTodosCorrectamente()
    {
        var producto2 = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Producto de prueba 2",
            Codigo = "PRUEBA456",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres",
            Precio = 200,
            LineaProducto = "Linea de prueba",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["http://example.com/imagen2.jpg"],
            EstadoActivo = true
        };

        _repositorioProducto.Agregar(_producto);
        _repositorioProducto.Agregar(producto2);
        var productos = _repositorioProducto.ObtenerTodos().ToList();
        Assert.AreEqual(productos.Count, 2);
        CollectionAssert.Contains(productos, _producto);
        CollectionAssert.Contains(productos, producto2);
    }

    [TestMethod]
    public void ObtenerPorFiltros_ConNombre_RetornaProductosFiltrados()
    {
        var producto2 = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Pasta carbonara larga",
            Codigo = "PASTA01",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres",
            Precio = 200,
            LineaProducto = "Pastas",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["http://example.com/imagen2.jpg"],
            EstadoActivo = true
        };

        _repositorioProducto.Agregar(_producto);
        _repositorioProducto.Agregar(producto2);

        var resultado = _repositorioProducto.ObtenerPorFiltros(null, null, "Pasta").ToList();

        Assert.AreEqual(1, resultado.Count);
        CollectionAssert.Contains(resultado, producto2);
    }

    [TestMethod]
    public void ObtenerPorFiltros_ConLineaProducto_RetornaProductosFiltrados()
    {
        var producto2 = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Producto de prueba 2",
            Codigo = "PRUEBA456",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres",
            Precio = 200,
            LineaProducto = "Otra linea",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["http://example.com/imagen2.jpg"],
            EstadoActivo = true
        };

        _repositorioProducto.Agregar(_producto);
        _repositorioProducto.Agregar(producto2);

        var resultado = _repositorioProducto
            .ObtenerPorFiltros("Linea de prueba", null, null).ToList();

        Assert.AreEqual(1, resultado.Count);
        CollectionAssert.Contains(resultado, _producto);
    }

    [TestMethod]
    public void ObtenerPorFiltros_ConCategoria_RetornaProductosFiltrados()
    {
        var producto2 = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Producto de prueba 2",
            Codigo = "PRUEBA456",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres",
            Precio = 200,
            LineaProducto = "Linea de prueba",
            Categoria = CategoriaProducto.Parrilla,
            LinksImagenes = ["http://example.com/imagen2.jpg"],
            EstadoActivo = true
        };

        _repositorioProducto.Agregar(_producto);
        _repositorioProducto.Agregar(producto2);

        var resultado = _repositorioProducto
            .ObtenerPorFiltros(null, CategoriaProducto.Pastas, null).ToList();

        Assert.AreEqual(1, resultado.Count);
        CollectionAssert.Contains(resultado, _producto);
    }

    [TestMethod]
    public void ObtenerPorFiltros_SinFiltros_RetornaTodos()
    {
        _repositorioProducto.Agregar(_producto);

        var resultado = _repositorioProducto.ObtenerPorFiltros(null, null, null).ToList();

        Assert.AreEqual(1, resultado.Count);
    }

    [TestMethod]
    public void ObtenerPorCodigo_ProductoExistente_DevuelveProducto()
    {
        var producto = new Producto
        {
            Codigo = "PROD001",
            Nombre = "Milanesa napolitana",
            Descripcion = "Milanesa napolitana con salsa de tomate y queso derretido",
            Precio = 500,
            LineaProducto = "Minutas clasicas",
            Categoria = CategoriaProducto.Parrilla,
            LinksImagenes = ["http://ejemplo.com/imagen1.jpg"],
            EstadoActivo = true
        };

        _repositorioProducto.Agregar(producto);

        var resultado = _repositorioProducto.ObtenerPorCodigo("PROD001");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("PROD001", resultado.Codigo);
    }

    [TestMethod]
    public void ObtenerPorCodigo_ProductoInexistente_DevuelveNull()
    {
        var resultado = _repositorioProducto.ObtenerPorCodigo("INEXISTENTE");
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void ModificarProducto_PedidoExistente_SeModificaCorrectamente()
    {
        _repositorioProducto.Agregar(_producto);
        var productoModificado = new Producto
        {
            Id = _producto.Id,
            Nombre = "Producto de prueba2",
            Codigo = "PRUEBA124",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres2",
            Precio = 200,
            LineaProducto = "Linea de prueba2",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["http://example.com/imagen1.jpg"],
            EstadoActivo = true
        };

        _repositorioProducto.Modificar(productoModificado);
        Producto? productoEnBD = _repositorioProducto.Obtener(_producto.Id);

        Assert.IsNotNull(productoEnBD);
        Assert.AreEqual(_producto.Id, productoEnBD.Id);
        Assert.AreEqual(productoModificado.Nombre, productoEnBD.Nombre);
        Assert.AreEqual(productoModificado.Codigo, productoEnBD.Codigo);
        Assert.AreEqual(productoModificado.Precio, productoEnBD.Precio);
        Assert.AreEqual(productoModificado.LineaProducto, productoEnBD.LineaProducto);
        Assert.AreEqual(productoModificado.Categoria, productoEnBD.Categoria);
    }

    [TestMethod]
    public void ModificarProducto_ProductoNoExiste_NoLanzaExcepcion()
    {
        var productoInexistente = new Producto
        {
            Id = Guid.NewGuid(),
            Nombre = "Producto de prueba2",
            Codigo = "PRUEBA124",
            Descripcion = "Descripcion de prueba con mas de veinte caracteres2",
            Precio = 200,
            LineaProducto = "Linea de prueba2",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = ["http://example.com/imagen1.jpg"],
            EstadoActivo = true
        };
        _repositorioProducto.Modificar(productoInexistente);
    }

    [TestMethod]
    public void EliminarProducto_ProductoExistente_SeEliminaCorrectamente()
    {
        _repositorioProducto.Agregar(_producto);

        _repositorioProducto.Eliminar(_producto.Id);
        Producto? productoEnBD = _repositorioProducto.Obtener(_producto.Id);

        Assert.IsNull(productoEnBD);
    }

    [TestMethod]
    public void EliminarPedido_PedidoNoExiste_NoLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();

        _repositorioProducto.Eliminar(idInexistente);
    }
}
