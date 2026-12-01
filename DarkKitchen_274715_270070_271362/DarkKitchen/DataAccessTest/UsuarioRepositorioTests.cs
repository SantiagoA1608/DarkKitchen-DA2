using DataAccess;
using DataAccess.Contexto;
using Dominio;
using Dominio.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessTest;

[TestClass]
public class UsuarioRepositorioTests
{
    private AppDbContext _context = null!;
    private UsuarioRepositorio _repositorioUsuario = null!;
    private Usuario _usuario = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _context = CreateDbContext(Guid.NewGuid().ToString());
        _repositorioUsuario = new UsuarioRepositorio(_context);
        _usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AgregarUsuario_SeAgregaCorrectamente()
    {
        _repositorioUsuario.Agregar(_usuario);
        Usuario usuarioEnDb = _context.Set<Usuario>().Find(_usuario.Id);
        Assert.AreEqual(usuarioEnDb.Email, _usuario.Email);
    }

    [TestMethod]
    public void ObtenerUsuario_UsuarioExistente_SeObtieneCorrectamente()
    {
        _repositorioUsuario.Agregar(_usuario);
        Usuario usuarioEnBdd = _repositorioUsuario.Obtener(_usuario.Id);
        Assert.AreEqual(usuarioEnBdd.Email, _usuario.Email);
        Assert.AreEqual(usuarioEnBdd.Id, _usuario.Id);
    }

    [TestMethod]
    public void ObtenerUsuario_UsuarioNoExiste_DevuelveNull()
    {
        var idInexistente = Guid.NewGuid();
        Usuario? usuarioEnBdd = _repositorioUsuario.Obtener(idInexistente);

        Assert.IsNull(usuarioEnBdd);
    }

    [TestMethod]
    public void ObtenerUsuarioPorEmail_UsuarioExistente_SeObtieneCorrectamente()
    {
        _repositorioUsuario.Agregar(_usuario);
        Usuario? usuarioEnBdd = _repositorioUsuario.ObtenerPorEmail(_usuario.Email!);

        Assert.IsNotNull(usuarioEnBdd);
        Assert.AreEqual(_usuario.Id, usuarioEnBdd.Id);
        Assert.AreEqual(_usuario.Email, usuarioEnBdd.Email);
    }

    [TestMethod]
    public void ObtenerUsuarioPorEmail_UsuarioNoExiste_DevuelveNull()
    {
        var emailInexistente = "correo.inexistente@example.com";
        Usuario? usuarioEnBdd = _repositorioUsuario.ObtenerPorEmail(emailInexistente);

        Assert.IsNull(usuarioEnBdd);
    }

    [TestMethod]
    public void BuscarUsuarios_PorNombreYApellido_SeObtienenCorrectamente()
    {
        var nuevoUsuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana.gomez@example.com",
            Telefono = "099654321",
            Contrasena = "Contrasena@Valida2",
            Rol = RolUsuario.Administrativo
        };

        _repositorioUsuario.Agregar(_usuario);
        _repositorioUsuario.Agregar(nuevoUsuario);

        var usuarios = _repositorioUsuario.Buscar("Juan", "Perez").ToList();

        Assert.AreEqual(1, usuarios.Count);
        Assert.AreEqual("Juan", usuarios[0].Nombre);
        Assert.AreEqual("Perez", usuarios[0].Apellido);
    }

    [TestMethod]
    public void BuscarUsuarios_SinParametros_DevuelveTodos()
    {
        var nuevoUsuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana.gomez@example.com",
            Telefono = "099654321",
            Contrasena = "Contrasena@Valida2",
            Rol = RolUsuario.Administrativo
        };

        _repositorioUsuario.Agregar(_usuario);
        _repositorioUsuario.Agregar(nuevoUsuario);

        var usuarios = _repositorioUsuario.Buscar(null, null).ToList();

        Assert.AreEqual(2, usuarios.Count);
    }

    [TestMethod]
    public void ObtenerTodos_UsuarioExistente_SeObtieneCorrectamente()
    {
        var nuevoUsuario = new Usuario()
        {
            Id = Guid.NewGuid(),
            Nombre = "Nombre",
            Apellido = "Apellido",
            Email = "email@email.com",
            Telefono = "099672938",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente,
        };
        _repositorioUsuario.Agregar(_usuario);
        _repositorioUsuario.Agregar(nuevoUsuario);
        var usuarios = _repositorioUsuario.ObtenerTodos().ToList();
        Assert.AreEqual(usuarios.Count, 2);
        CollectionAssert.Contains(usuarios, _usuario);
        CollectionAssert.Contains(usuarios, nuevoUsuario);
    }

    [TestMethod]
    public void ModificarUsuario_UsuarioExistente_SeModificaCorrectamente()
    {
        _repositorioUsuario.Agregar(_usuario);
        var usuarioModificado = new Usuario
        {
            Id = _usuario.Id,
            Nombre = "Nombre Modificado",
            Email = "modificado@example.com",
            Telefono = "099111222",
            Contrasena = "Contrasena@Nueva1",
            Rol = RolUsuario.Administrativo
        };

        _repositorioUsuario.Modificar(usuarioModificado);
        Usuario? usuarioEnBdd = _repositorioUsuario.Obtener(_usuario.Id);

        Assert.IsNotNull(usuarioEnBdd);
        Assert.AreEqual("Nombre Modificado", usuarioEnBdd.Nombre);
        Assert.AreEqual("modificado@example.com", usuarioEnBdd.Email);
        Assert.AreEqual("099111222", usuarioEnBdd.Telefono);
        Assert.AreEqual(_usuario.Contrasena, usuarioEnBdd.Contrasena);
    }

    [TestMethod]
    public void ModificarUsuario_UsuarioNoExiste_NoLanzaExcepcion()
    {
        var usuarioInexistente = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Nombre",
            Email = "inexistente@example.com",
            Telefono = "099123123",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Modificar(usuarioInexistente);
    }

    [TestMethod]
    public void EliminarUsuario_UsuarioExistente_SeEliminaCorrectamente()
    {
        _repositorioUsuario.Agregar(_usuario);

        _repositorioUsuario.Eliminar(_usuario.Id);
        Usuario? usuarioEnBdd = _repositorioUsuario.Obtener(_usuario.Id);

        Assert.IsNull(usuarioEnBdd);
    }

    [TestMethod]
    public void EliminarUsuario_UsuarioNoExiste_NoLanzaExcepcion()
    {
        var idInexistente = Guid.NewGuid();

        _repositorioUsuario.Eliminar(idInexistente);
    }

    private AppDbContext CreateDbContext(string nombreDb)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(nombreDb).Options;
        return new AppDbContext(options);
    }
}
