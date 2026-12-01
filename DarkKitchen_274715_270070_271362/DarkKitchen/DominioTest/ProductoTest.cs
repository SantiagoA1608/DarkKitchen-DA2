using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;

namespace DominioTest;

[TestClass]
public class ProductoTest
{
    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarNombre_NombreMenorDiezCaracteres_DebeLanzarExcepcion()
    {
        var producto = new Producto()
        {
            Nombre = "A",
            Codigo = "ABC123",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };

        producto.ValidarNombre();
    }

    [TestMethod]
    public void ValidarNombre_NombreValido_NoLanzaExcepcion()
    {
        var producto = new Producto
        {
            Nombre = "Nombre valido",
            Codigo = "ABC123",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };

        producto.ValidarNombre();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarNombre_NombreNulo_DebeLanzarExcepcion()
    {
        var producto = new Producto()
        {
            Nombre = null,
            Codigo = "ABC123",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };
        producto.ValidarNombre();
    }

    [TestMethod]
    public void ValidarCodigo_CodigoValido_NoLanzaExcepcion()
    {
        var producto = new Producto
        {
            Nombre = "Nombre valido",
            Codigo = "ABC123",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };

        producto.ValidarCodigo();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarCodigo_CodigoMenorCincoCaracteres_DebeLanzarExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "1as",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };

        producto.ValidarCodigo();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarCodigo_CodigoMayorVeinteCaracteres_DebeLanzarExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo_de_producto_demasiado_largo",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };

        producto.ValidarCodigo();
    }

    [TestMethod]
    public void ValidarDescripcion_DescripcionValida_NoLanzaExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
        };

        producto.ValidarDescripcion();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarDescripcion_DescripcionMenorVeinteCaracteres_DebeLanzarExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion corta",
        };

        producto.ValidarDescripcion();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarDescripcion_DescripcionMayorQuinientosCaracteres_DebeLanzarExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = new string('a', 501),
        };

        producto.ValidarDescripcion();
    }

    [TestMethod]
    public void ValidarImagenes_FotosValidas_NoLanzaExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
            LinksImagenes = ["foto1.jpg", "foto2.jpg"]
        };

        producto.ValidarImagenes();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarImagenes_MasDeTresFotos_DebeLanzarExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
            LinksImagenes = ["foto1.jpg", "foto2.jpg", "foto3.jpg", "foto4.jpg"]
        };

        producto.ValidarImagenes();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionProductoInvalido))]
    public void ValidarImagenes_SinFotos_DebeLanzarExcepcion()
    {
        var producto = new Producto
        {
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
            LinksImagenes = []
        };

        producto.ValidarImagenes();
    }

    [TestMethod]
    public void ObtenerAtributos_DevuelveValoresAsignados()
    {
        var id = Guid.NewGuid();
        List<string> imagenes = ["foto1.jpg", "foto2.jpg"];
        var producto = new Producto
        {
            Id = id,
            Codigo = "codigo123",
            Nombre = "Nombre valido",
            Descripcion = "Descripcion valida de mas de veinte caracteres",
            Precio = 10,
            LineaProducto = "LineaProducto ejemplo",
            Categoria = CategoriaProducto.Pastas,
            LinksImagenes = imagenes,
            EstadoActivo = true
        };

        Assert.AreEqual(id, producto.Id);
        Assert.AreEqual("codigo123", producto.Codigo);
        Assert.AreEqual("Nombre valido", producto.Nombre);
        Assert.AreEqual("Descripcion valida de mas de veinte caracteres", producto.Descripcion);
        Assert.AreEqual(10, producto.Precio);
        Assert.AreEqual("LineaProducto ejemplo", producto.LineaProducto);
        Assert.AreEqual(CategoriaProducto.Pastas, producto.Categoria);
        Assert.AreSame(imagenes, producto.LinksImagenes);
        Assert.IsTrue(producto.EstadoActivo);
    }
}
