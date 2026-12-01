using Dominio;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;
using LogicaNegocio;

namespace LogicaNegocioTest;

public class ImportadorTest : IImportador
{
    public string Nombre => "ImportadorTest";
    public string Descripcion => "Importador de prueba";
    public IEnumerable<Producto> Importar(Stream archivo) => [];
}

public class ImportadorSinConstructorVacio(string text) : IImportador
{
    public string Nombre => "SinConstructor";
    public string Descripcion => text;

    public IEnumerable<Producto> Importar(Stream archivo) => [];
}

public abstract class ImportadorAbstracto : IImportador
{
    public string Nombre => "Abstracto";
    public string Descripcion => "Abstracto";
    public abstract IEnumerable<Producto> Importar(Stream archivo);
}

[TestClass]
public class ImportadorManagerTests
{
    private string _testPluginsPath = null!;

    [TestInitialize]
    public void Setup()
    {
        _testPluginsPath = AppDomain.CurrentDomain.BaseDirectory;
    }

    [TestMethod]
    public void ObtenerImportadoresDisponibles_DevuelvePluginsCorrectamente()
    {
        var manager = new ImportadorManager(_testPluginsPath);

        var disponibles = manager.ObtenerImportadoresDisponibles().ToList();

        Assert.IsTrue(disponibles.Any(i => i.Nombre == "ImportadorTest"));
        Assert.IsTrue(disponibles.Any(i => i.Descripcion == "Importador de prueba"));

        // No deben listarse los invalidos, abstractos o con constructor no vacio
        Assert.IsFalse(disponibles.Any(i => i.Nombre == "SinConstructor"));
        Assert.IsFalse(disponibles.Any(i => i.Nombre == "Abstracto"));
    }

    [TestMethod]
    public void ObtenerImportadoresDisponibles_CarpetaNoExiste_RetornaVacio()
    {
        var manager = new ImportadorManager("CarpetaInexistente_12345");

        var disponibles = manager.ObtenerImportadoresDisponibles().ToList();

        Assert.AreEqual(0, disponibles.Count);
    }

    [TestMethod]
    public void ObtenerImportadoresDisponibles_DllCorrupto_NoExplotaYRetornaVacio()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        var corruptDllPath = Path.Combine(tempDir, "corrupto.dll");
        File.WriteAllText(corruptDllPath, "Texto plano no legible por Assembly.Load");

        try
        {
            var manager = new ImportadorManager(tempDir);
            var disponibles = manager.ObtenerImportadoresDisponibles().ToList();

            Assert.AreEqual(0, disponibles.Count);
        }
        finally
        {
            if(Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, true);
            }
        }
    }

    [TestMethod]
    public void ObtenerImportador_PluginExistente_RetornaInstancia()
    {
        var manager = new ImportadorManager(_testPluginsPath);

        var importador = manager.ObtenerImportador("ImportadorTest");

        Assert.IsNotNull(importador);
        Assert.AreEqual("ImportadorTest", importador.Nombre);
    }

    [TestMethod]
    public void ObtenerImportador_NoExistente_LanzaExcepcion()
    {
        var manager = new ImportadorManager(_testPluginsPath);

        var ex = Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(() =>
            manager.ObtenerImportador("Inexistente"));

        Assert.AreEqual("El importador 'Inexistente' no fue encontrado.", ex.Message);
    }

    [TestMethod]
    public void ObtenerImportador_NombreVacio_LanzaExcepcion()
    {
        var manager = new ImportadorManager(_testPluginsPath);

        var ex = Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(() =>
            manager.ObtenerImportador(" "));

        Assert.AreEqual("El nombre del importador no puede estar vacío", ex.Message);
    }

    [TestMethod]
    public void ObtenerImportador_PluginExistenteEnMiniscula_RetornaInstancia()
    {
        var manager = new ImportadorManager(_testPluginsPath);

        var importador = manager.ObtenerImportador("importadortest");

        Assert.IsNotNull(importador);
        Assert.AreEqual("ImportadorTest", importador.Nombre);
    }
}
