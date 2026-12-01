using Dominio;
using Dominio.Enums;
using IDataAccess;
using ILogicaNegocio.Excepciones;
using LogicaNegocio;
using Moq;

namespace LogicaNegocioTest;

[TestClass]
public class LogicaUsuarioTests
{
    private Mock<IUsuarioRepositorio> _repositorioUsuario = null!;
    private LogicaUsuario _logicaUsuario = null!;
    private Usuario _usuario = null!;
    [TestInitialize]
    public void TestInitialize()
    {
        _repositorioUsuario = new Mock<IUsuarioRepositorio>(MockBehavior.Strict);
        _logicaUsuario = new LogicaUsuario(_repositorioUsuario.Object);
        _usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena!Valida1A",
            Rol = RolUsuario.Cliente
        };
    }

    [TestMethod]
    public void CrearUsuario_UsuarioCorrecto_SeCreaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Apellido = "Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };
        _repositorioUsuario.Setup(repositorio => repositorio.ObtenerPorEmail(usuario.Email!)).Returns((Usuario?)null);
        _repositorioUsuario.Setup(repositorio => repositorio.Agregar(It.IsAny<Usuario>())).Returns(usuario);

        var usuarioAgregado = _logicaUsuario.CrearUsuario(usuario);

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(usuarioAgregado.Email, usuario.Email);
        Assert.AreEqual(usuarioAgregado.Id, usuario.Id);
    }

    [TestMethod]
    public void CrearUsuario_EmailExistente_LanzaExcepcionObjetoYaExiste()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Apellido = "Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Setup(repositorio => repositorio.ObtenerPorEmail(usuario.Email!)).Returns(usuario);

        Assert.ThrowsException<ExcepcionObjetoYaExiste>(() => _logicaUsuario.CrearUsuario(usuario));
    }

    [TestMethod]
    public void RegistrarUsuario_UsuarioCorrecto_SeRegistraCorrectamenteConRolCliente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Apellido = "Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Administrativo
        };

        _repositorioUsuario.Setup(repositorio => repositorio.ObtenerPorEmail(usuario.Email!)).Returns((Usuario?)null);
        _repositorioUsuario
            .Setup(repositorio => repositorio.Agregar(It.Is<Usuario>(u => u.Rol == RolUsuario.Cliente)))
            .Returns<Usuario>(u => u);

        var usuarioRegistrado = _logicaUsuario.RegistrarUsuario(usuario);

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(usuario.Email, usuarioRegistrado.Email);
        Assert.AreEqual(RolUsuario.Cliente, usuarioRegistrado.Rol);
    }

    [TestMethod]
    public void RegistrarUsuario_EmailExistente_LanzaExcepcionObjetoYaExiste()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Apellido = "Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Setup(repositorio => repositorio.ObtenerPorEmail(usuario.Email!)).Returns(usuario);

        Assert.ThrowsException<ExcepcionObjetoYaExiste>(() => _logicaUsuario.RegistrarUsuario(usuario));
    }

    [TestMethod]
    public void ObtenerUsuario_UsuarioExistente_SeObtieneCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Setup(repositorio => repositorio.Obtener(usuario.Id)).Returns(usuario);

        var usuarioObtenido = _logicaUsuario.ObtenerUsuario(usuario.Id);

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(usuario.Id, usuarioObtenido.Id);
        Assert.AreEqual(usuario.Email, usuarioObtenido.Email);
    }

    [TestMethod]
    public void ObtenerUsuario_UsuarioNoExiste_LanzaExcepcionObjetoNoEncontrado()
    {
        var idInexistente = Guid.NewGuid();
        _repositorioUsuario.Setup(repositorio => repositorio.Obtener(idInexistente)).Returns((Usuario?)null);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(() => _logicaUsuario.ObtenerUsuario(idInexistente));
    }

    [TestMethod]
    public void BuscarUsuarios_PorNombreYApellido_SeObtienenCorrectamente()
    {
        List<Usuario> usuarios =
        [
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = "Juan",
                Apellido = "Perez",
                Email = "juan.perez@example.com",
                Telefono = "099123456",
                Contrasena = "Contrasena@Valida1",
                Rol = RolUsuario.Cliente
            }

        ];

        _repositorioUsuario.Setup(repositorio => repositorio.Buscar("Juan", "Perez")).Returns(usuarios);

        var usuariosObtenidos = _logicaUsuario.BuscarUsuarios("Juan", "Perez").ToList();

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(1, usuariosObtenidos.Count);
        Assert.AreEqual("Juan", usuariosObtenidos[0].Nombre);
        Assert.AreEqual("Perez", usuariosObtenidos[0].Apellido);
    }

    [TestMethod]
    public void BuscarUsuarios_SinCoincidencias_DevuelveListaVacia()
    {
        _repositorioUsuario.Setup(repositorio => repositorio.Buscar("No", "Existe")).Returns([]);

        var usuariosObtenidos = _logicaUsuario.BuscarUsuarios("No", "Existe").ToList();

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(0, usuariosObtenidos.Count);
    }

    [TestMethod]
    public void ObtenerTodosUsuarios_UsuariosExistentes_SeObtienenCorrectamente()
    {
        List<Usuario> usuarios =
        [
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = "Juan Perez Lopez",
                Email = "juan.perez@example.com",
                Telefono = "099123456",
                Contrasena = "Contrasena@Valida1",
                Rol = RolUsuario.Cliente
            },
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = "Ana Gomez",
                Email = "ana.gomez@example.com",
                Telefono = "099654321",
                Contrasena = "Contrasena@Valida2",
                Rol = RolUsuario.Administrativo
            }

        ];

        _repositorioUsuario.Setup(repositorio => repositorio.ObtenerTodos()).Returns(usuarios);

        var usuariosObtenidos = _logicaUsuario.ObtenerTodosUsuarios().ToList();

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(2, usuariosObtenidos.Count);
        CollectionAssert.Contains(usuariosObtenidos, usuarios[0]);
        CollectionAssert.Contains(usuariosObtenidos, usuarios[1]);
    }

    [TestMethod]
    public void ObtenerTodosUsuarios_SinUsuarios_DevuelveListaVacia()
    {
        _repositorioUsuario.Setup(repositorio => repositorio.ObtenerTodos()).Returns([]);

        var usuariosObtenidos = _logicaUsuario.ObtenerTodosUsuarios().ToList();

        _repositorioUsuario.VerifyAll();
        Assert.AreEqual(0, usuariosObtenidos.Count);
    }

    [TestMethod]
    public void ModificarUsuario_UsuarioExistente_SeModificaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Setup(repositorio => repositorio.Obtener(usuario.Id)).Returns(usuario);
        _repositorioUsuario.Setup(repositorio => repositorio.Modificar(usuario));

        _logicaUsuario.ModificarUsuario(usuario);

        _repositorioUsuario.VerifyAll();
    }

    [TestMethod]
    public void ModificarUsuario_UsuarioNoExiste_LanzaExcepcionObjetoNoEncontrado()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Setup(repositorio => repositorio.Obtener(usuario.Id)).Returns((Usuario?)null);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(() => _logicaUsuario.ModificarUsuario(usuario));
    }

    [TestMethod]
    public void EliminarUsuario_UsuarioExistente_SeEliminaCorrectamente()
    {
        var id = Guid.NewGuid();
        var usuario = new Usuario
        {
            Id = id,
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _repositorioUsuario.Setup(repositorio => repositorio.Obtener(id)).Returns(usuario);
        _repositorioUsuario.Setup(repositorio => repositorio.Eliminar(id));

        _logicaUsuario.EliminarUsuario(id);

        _repositorioUsuario.VerifyAll();
    }

    [TestMethod]
    public void EliminarUsuario_UsuarioNoExiste_LanzaExcepcionObjetoNoEncontrado()
    {
        var idInexistente = Guid.NewGuid();
        _repositorioUsuario.Setup(repositorio => repositorio.Obtener(idInexistente)).Returns((Usuario?)null);

        Assert.ThrowsException<ExcepcionObjetoNoEncontrado>(() => _logicaUsuario.EliminarUsuario(idInexistente));
    }

    [TestMethod]
    public void RegistrarUsuario_AsignaRolCliente()
    {
        var u = _usuario;
        _repositorioUsuario.Setup(r => r.ObtenerPorEmail(u.Email!)).Returns((Usuario?)null);
        _repositorioUsuario.Setup(r => r.Agregar(u)).Returns(u);

        var resultado = _logicaUsuario.RegistrarUsuario(u);

        Assert.AreEqual(RolUsuario.Cliente, resultado.Rol);
    }

    [TestMethod]
    public void ModificarUsuario_Existe_LlamaAlRepo()
    {
        var u = _usuario;
        _repositorioUsuario.Setup(r => r.Obtener(u.Id)).Returns(u);
        _repositorioUsuario.Setup(r => r.Modificar(u));
        _logicaUsuario.ModificarUsuario(u);

        _repositorioUsuario.Verify(r => r.Modificar(u), Times.Once);
    }

    [TestMethod]
    public void BuscarUsuarios_DelegaAlRepo()
    {
        _repositorioUsuario.Setup(r => r.Buscar("Juan", null)).Returns([]);

        var resultado = _logicaUsuario.BuscarUsuarios("Juan", null);

        Assert.IsNotNull(resultado);
        _repositorioUsuario.Verify(r => r.Buscar("Juan", null), Times.Once);
    }
}
