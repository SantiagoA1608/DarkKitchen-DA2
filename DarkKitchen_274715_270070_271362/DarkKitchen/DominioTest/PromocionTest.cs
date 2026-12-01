using Dominio;
using Dominio.Excepciones;

namespace DominioTest;

[TestClass]
public class PromocionTest
{
    [TestInitialize]
    public void SetUp()
    {
    }

    [TestMethod]
    public void ValidarNombre_NombreValido_NoLanzaExcepcion()
    {
        var promocion = new Promocion { Nombre = "Black Friday" };

        promocion.ValidarNombre();
    }

    [TestMethod]
    public void ValidarNombre_NombreNulo_DebeLanzarExcepcion()
    {
        var promocion = new Promocion { Nombre = null };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarNombre);
    }

    [TestMethod]
    public void ValidarNombre_NombreVacio_DebeLanzarExcepcion()
    {
        var promocion = new Promocion { Nombre = "   " };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarNombre);
    }

    [TestMethod]
    public void ValidarFechas_FechasValidas_NoLanzaExcepcion()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30)
        };

        promocion.ValidarFechas();
    }

    [TestMethod]
    public void ValidarFechas_FechaHastaAnteriorAFechaDesde_DebeLanzarExcepcion()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 30),
            FechaHasta = new DateTime(2026, 1, 25)
        };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarFechas);
    }

    [TestMethod]
    public void ValidarFechas_FechaHastaIgualAFechaDesde_DebeLanzarExcepcion()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 25)
        };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarFechas);
    }

    [TestMethod]
    public void ValidarPorcentaje_PorcentajeValido_NoLanzaExcepcion()
    {
        var promocion = new Promocion { PorcentajeDescuento = 15 };

        promocion.ValidarPorcentaje();
    }

    [TestMethod]
    public void ValidarPorcentaje_PorcentajeCero_DebeLanzarExcepcion()
    {
        var promocion = new Promocion { PorcentajeDescuento = 0 };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarPorcentaje);
    }

    [TestMethod]
    public void ValidarPorcentaje_PorcentajeNegativo_DebeLanzarExcepcion()
    {
        var promocion = new Promocion { PorcentajeDescuento = -5 };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarPorcentaje);
    }

    [TestMethod]
    public void ValidarPorcentaje_PorcentajeMayorACien_DebeLanzarExcepcion()
    {
        var promocion = new Promocion { PorcentajeDescuento = 101 };

        Assert.ThrowsException<ExcepcionPromocionInvalida>(promocion.ValidarPorcentaje);
    }

    [TestMethod]
    public void ValidarPorcentaje_PorcentajeCien_NoLanzaExcepcion()
    {
        var promocion = new Promocion { PorcentajeDescuento = 100 };

        promocion.ValidarPorcentaje();
    }

    [TestMethod]
    public void EstaVigente_FechaEntrePeriodo_RetornaVerdadero()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30)
        };

        var resultado = promocion.EstaVigente(new DateTime(2026, 1, 27));

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void EstaVigente_FechaAntesDePeriodo_RetornaFalso()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30)
        };

        var resultado = promocion.EstaVigente(new DateTime(2026, 1, 20));

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaVigente_FechaDespuesDePeriodo_RetornaFalso()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30)
        };

        var resultado = promocion.EstaVigente(new DateTime(2026, 2, 1));

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EstaVigente_FechaEnFechaDesde_RetornaVerdadero()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30)
        };

        var resultado = promocion.EstaVigente(new DateTime(2026, 1, 25));

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void EstaVigente_FechaEnFechaHasta_RetornaVerdadero()
    {
        var promocion = new Promocion
        {
            FechaDesde = new DateTime(2026, 1, 25),
            FechaHasta = new DateTime(2026, 1, 30)
        };

        var resultado = promocion.EstaVigente(new DateTime(2026, 1, 30));

        Assert.IsTrue(resultado);
    }
}
