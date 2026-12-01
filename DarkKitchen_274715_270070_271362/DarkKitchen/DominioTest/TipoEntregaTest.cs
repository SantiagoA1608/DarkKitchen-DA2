using Dominio;
using Dominio.Excepciones;

namespace DominioTest;

[TestClass]
public class TipoEntregaTest
{
    [TestMethod]
    public void TipoEntregaCorrecto_NoLanzaExcepcion()
    {
        var tipoEntregaNuevo = new TipoEntrega()
        {
            Nombre = "24hs"
        };
        tipoEntregaNuevo.VerificarTipoEntrega();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void PrecioEntregaNegativo_LanzaExcepcion()
    {
        var tipoEntrega = new TipoEntrega
        {
            Precio = -100,
        };
        tipoEntrega.VerificarTipoEntrega();
    }

    [TestMethod]
    public void NombreTipoEntregaCorrecto_NoLanzaExcepcion()
    {
        var tipoEntrega = new TipoEntrega { Precio = 100, Nombre = "NombreCorrecto" };
        tipoEntrega.VerificarTipoEntrega();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionTipoEntregaInvalido))]
    public void NombreTipoEntregaNull_LanzaExcepcion()
    {
        var tipoEntrega = new TipoEntrega { Precio = 100, Nombre = null };
        tipoEntrega.VerificarTipoEntrega();
    }
}
