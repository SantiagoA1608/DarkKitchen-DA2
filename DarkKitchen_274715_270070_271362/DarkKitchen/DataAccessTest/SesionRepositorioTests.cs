using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;
[TestClass]
public class SesionRepositorioTests
{
    private AppDbContext _context = null!;
    private SesionRepositorio _repositorio = null!;

    [TestInitialize]
    public void Initialize()
    {
        _context = CreateDbContext(Guid.NewGuid().ToString());
        _repositorio = new SesionRepositorio(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarSesionTest_SeAgregaCorrectamente()
    {
        var token = Guid.NewGuid().ToString();
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Id = Guid.NewGuid(), Token = token, UsuarioId = usuarioId };

        _repositorio.Agregar(sesion);

        Sesion? sesionEnBD = _context.Sesiones.Find(sesion.Id);
        Assert.IsNotNull(sesionEnBD);
        Assert.AreEqual(sesionEnBD.Token, token);
    }

    [TestMethod]
    public void ObtenerTodasLasSesionesCorrectamente()
    {
        var token = Guid.NewGuid().ToString();
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion { Id = Guid.NewGuid(), Token = token, UsuarioId = usuarioId };
        var token2 = Guid.NewGuid().ToString();
        var sesion2 = new Sesion { Id = Guid.NewGuid(), Token = token2, UsuarioId = usuarioId };

        _repositorio.Agregar(sesion);
        _repositorio.Agregar(sesion2);

        var sesionesEnBd = _repositorio.ObtenerTodas().ToList();
        Assert.AreEqual(2, sesionesEnBd.Count);
        CollectionAssert.AreEquivalent(new List<Sesion> { sesion, sesion2 }, sesionesEnBd);
    }

    private static AppDbContext CreateDbContext(string nombreDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(nombreDb).Options;
        return new AppDbContext(options);
    }
}
