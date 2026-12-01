using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class AuditoriaRepositorioTests
{
    private AppDbContext _context = null!;
    private AuditoriaRepositorio _repositorio = null!;

    [TestInitialize]
    public void Initialize()
    {
        _context = CreateDbContext(Guid.NewGuid().ToString());
        _repositorio = new AuditoriaRepositorio(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Agregar_RegistroValido_SeAgregaCorrectamente()
    {
        var registro = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = Guid.NewGuid(),
            DescripcionCambio = "Producto creado: nombre 'Test'",
            UsuarioResponsable = "admin@test.com"
        };

        _repositorio.Agregar(registro);

        var enDb = _context.RegistrosAuditoria.Find(registro.Id);
        Assert.IsNotNull(enDb);
        Assert.AreEqual(registro.NombreEntidad, enDb.NombreEntidad);
        Assert.AreEqual(registro.UsuarioResponsable, enDb.UsuarioResponsable);
    }

    [TestMethod]
    public void ObtenerPorFiltros_DosRegistros_RetornaAmbos()
    {
        var fechaDesde = DateTime.Now.AddMinutes(-1);
        var fechaHasta = DateTime.Now.AddMinutes(1);
        var registro1 = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = Guid.NewGuid(),
            DescripcionCambio = "Producto creado",
            UsuarioResponsable = "admin@test.com"
        };
        var registro2 = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = Guid.NewGuid(),
            DescripcionCambio = "Producto modificado",
            UsuarioResponsable = "admin@test.com"
        };

        _repositorio.Agregar(registro1);
        _repositorio.Agregar(registro2);

        var resultado = _repositorio.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null).ToList();
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public void ObtenerPorFiltros_FiltradoPorEntidad_RetornaSoloLaEntidadCorrecta()
    {
        var fechaDesde = DateTime.Now.AddMinutes(-1);
        var fechaHasta = DateTime.Now.AddMinutes(1);
        var registroProducto = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = Guid.NewGuid(),
            DescripcionCambio = "Producto creado",
            UsuarioResponsable = "admin@test.com"
        };
        var registroPromocion = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PROMOCION",
            IdEntidad = Guid.NewGuid(),
            DescripcionCambio = "Promocion creada",
            UsuarioResponsable = "admin@test.com"
        };

        _repositorio.Agregar(registroProducto);
        _repositorio.Agregar(registroPromocion);

        var resultado = _repositorio.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", null).ToList();

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("PRODUCTO", resultado[0].NombreEntidad);
    }

    [TestMethod]
    public void ObtenerPorFiltros_ConIdEntidad_RetornaSoloElRegistroCorrecto()
    {
        var fechaDesde = DateTime.Now.AddMinutes(-1);
        var fechaHasta = DateTime.Now.AddMinutes(1);
        var idEntidad = Guid.NewGuid();

        var registroCorrecto = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = idEntidad,
            DescripcionCambio = "Producto creado",
            UsuarioResponsable = "admin@test.com"
        };
        var registroOtro = new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = Guid.NewGuid(),
            DescripcionCambio = "Otro producto creado",
            UsuarioResponsable = "admin@test.com"
        };

        _repositorio.Agregar(registroCorrecto);
        _repositorio.Agregar(registroOtro);

        var resultado = _repositorio.ObtenerPorFiltros(fechaDesde, fechaHasta, "PRODUCTO", idEntidad).ToList();

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual(idEntidad, resultado[0].IdEntidad);
    }

    private AppDbContext CreateDbContext(string nombreDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nombreDb)
            .Options;
        return new AppDbContext(options);
    }
}
