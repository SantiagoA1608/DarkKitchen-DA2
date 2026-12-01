using Dominio;
using Dominio.Enums;
using IDataAccess;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;
using LogicaNegocio;
using Moq;

namespace LogicaNegocioTest;

[TestClass]
public class LogicaSesionTests
{
    private LogicaSesion _logicaSesion = null!;
    private Mock<ILogicaUsuario> _logicaUsuario = null!;
    private Mock<ISesionRepositorio> _repositorio = null!;

    [TestInitialize]
    public void Initialize()
    {
        _repositorio = new Mock<ISesionRepositorio>(MockBehavior.Strict);
        _logicaUsuario = new Mock<ILogicaUsuario>(MockBehavior.Strict);
        _logicaSesion = new LogicaSesion(_logicaUsuario.Object, _repositorio.Object);
    }

    [TestMethod]
    public void CrearSesion_SeCreaCorrectamente()
    {
        var token = Guid.NewGuid().ToString();
        var pedro = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Pedro",
            Apellido = "Garcia",
            Email = "pedro@example.com",
            Contrasena = "Contrasena@Valida1",
            Telefono = "099123456",
            Rol = RolUsuario.Cliente
        };
        var pepe = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Pepe",
            Apellido = "Fernandez",
            Email = "pepe@example.com",
            Contrasena = "Contrasena@Valida2",
            Telefono = "099128756",
            Rol = RolUsuario.Administrativo
        };
        var usuariosEsperados = new List<Usuario> { pedro, pepe }.AsEnumerable();

        var sesion = new Sesion { Id = Guid.NewGuid(), Token = token, UsuarioId = pedro.Id };

        _logicaUsuario.Setup(logicaUsuario => logicaUsuario.ObtenerTodosUsuarios()).Returns(usuariosEsperados);
        _repositorio.Setup(repo => repo.Agregar(It.IsAny<Sesion>())).Returns(sesion);

        var resultado = _logicaSesion.CrearSesion(pedro.Email, pedro.Contrasena);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(resultado.UsuarioId, sesion.UsuarioId);
        _repositorio.VerifyAll();
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionCredencialesInvalidas))]
    public void CrearSesion_CredencialesInvalidas_DebeLanzarExcepcion()
    {
        var pedro = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Pedro",
            Apellido = "Garcia",
            Email = "pedro@example.com",
            Contrasena = "Contrasena@Valida1",
            Telefono = "099123456",
            Rol = RolUsuario.Cliente
        };
        var pepe = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Pepe",
            Apellido = "Fernandez",
            Email = "pepe@example.com",
            Contrasena = "Contrasena@Valida2",
            Telefono = "099128756",
            Rol = RolUsuario.Administrativo
        };
        var usuariosEsperados = new List<Usuario> { pedro, pepe }.AsEnumerable();

        _logicaUsuario.Setup(logicaUsuario => logicaUsuario.ObtenerTodosUsuarios()).Returns(usuariosEsperados);
        _logicaSesion.CrearSesion("mailInexistente@example.com", "Contrasena@Inexistente1");
    }

    [TestMethod]
    public void Autenticar_TokenExistente_DevuelveTrueYLaSesion()
    {
        var token = Guid.NewGuid().ToString();
        var idSesion = Guid.NewGuid();
        var sesionesEsperadas = new List<Sesion>
        {
            new Sesion
            {
                Id = idSesion,
                Token = token,
                UsuarioId = Guid.NewGuid()
            },
            new Sesion
            {
                Id = Guid.NewGuid(),
                Token = Guid.NewGuid().ToString(),
                UsuarioId = Guid.NewGuid()
            }
        }.AsEnumerable();

        _repositorio.Setup(repo => repo.ObtenerTodas()).Returns(sesionesEsperadas);
        var resultado = _logicaSesion.Autenticar(token);

        Assert.IsNotNull(resultado);
        Assert.IsTrue(resultado.Exito);
        Assert.AreEqual(idSesion, resultado.Sesion.Id);
        _repositorio.VerifyAll();
    }

    [TestMethod]
    public void Autenticar_TokenInexistente_DevuelveFalseYNull()
    {
        var token = Guid.NewGuid().ToString();
        var tokenInexistente = Guid.NewGuid().ToString();
        var sesionesEsperadas = new List<Sesion>
        {
            new Sesion
            {
                Id = Guid.NewGuid(),
                Token = token,
                UsuarioId = Guid.NewGuid()
            },
            new Sesion
            {
                Id = Guid.NewGuid(),
                Token = Guid.NewGuid().ToString(),
                UsuarioId = Guid.NewGuid()
            }
        }.AsEnumerable();

        _repositorio.Setup(repo => repo.ObtenerTodas()).Returns(sesionesEsperadas);
        var resultado = _logicaSesion.Autenticar(tokenInexistente);

        Assert.IsNull(resultado.Sesion);
        Assert.IsFalse(resultado.Exito);

        _repositorio.VerifyAll();
    }

    [TestMethod]
    public void Autorizar_RolCoincide_DevuelveTrueYUsuario()
    {
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion
        {
            Id = Guid.NewGuid(),
            Token = Guid.NewGuid().ToString(),
            UsuarioId = usuarioId
        };

        var usuario = new Usuario
        {
            Id = usuarioId,
            Nombre = "Pedro",
            Apellido = "Garcia",
            Email = "pedro@example.com",
            Contrasena = "Contrasena@Valida1",
            Telefono = "099123456",
            Rol = RolUsuario.Administrativo
        };

        _logicaUsuario.Setup(logicaUsuario => logicaUsuario.ObtenerUsuario(usuarioId)).Returns(usuario);

        var resultado = _logicaSesion.Autorizar(sesion, [RolUsuario.Administrativo]);

        Assert.IsTrue(resultado.Exito);
        Assert.AreEqual(usuarioId, resultado.Usuario.Id);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void Autorizar_RolNoCoincide_DevuelveFalseYUsuario()
    {
        var usuarioId = Guid.NewGuid();
        var sesion = new Sesion
        {
            Id = Guid.NewGuid(),
            Token = Guid.NewGuid().ToString(),
            UsuarioId = usuarioId
        };

        var usuario = new Usuario
        {
            Id = usuarioId,
            Nombre = "Pepe",
            Apellido = "Fernandez",
            Email = "pepe@example.com",
            Contrasena = "Contrasena@Valida2",
            Telefono = "099128756",
            Rol = RolUsuario.Cliente
        };

        _logicaUsuario.Setup(logicaUsuario => logicaUsuario.ObtenerUsuario(usuarioId)).Returns(usuario);

        var resultado = _logicaSesion.Autorizar(sesion, [RolUsuario.Administrativo]);

        Assert.IsFalse(resultado.Exito);
        Assert.AreEqual(usuarioId, resultado.Usuario.Id);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    [ExpectedException(typeof(ExcepcionCredencialesInvalidas))]
    public void CrearSesion_CredencialesInvalidas_LanzaExcepcion()
    {
        _logicaUsuario.Setup(x => x.ObtenerTodosUsuarios())
            .Returns(
            [
                new Usuario { Email = "otro@e.com", Contrasena = "Pass!" }
            ]);

        _logicaSesion.CrearSesion("nadie@e.com", "wrong");
    }

    [TestMethod]
    public void CrearSesion_Valida_DevuelveSesionConToken()
    {
        var usuario = new Usuario { Id = Guid.NewGuid(), Email = "j@e.com", Contrasena = "Pass!" };
        _logicaUsuario.Setup(x => x.ObtenerTodosUsuarios()).Returns([usuario]);
        _repositorio.Setup(r => r.Agregar(It.IsAny<Sesion>()))
            .Returns((Sesion s) => s);

        var sesion = _logicaSesion.CrearSesion("j@e.com", "Pass!");

        Assert.IsNotNull(sesion);
        Assert.AreEqual(usuario.Id, sesion.UsuarioId);
        Assert.IsFalse(string.IsNullOrEmpty(sesion.Token));
        _repositorio.Verify(r => r.Agregar(It.IsAny<Sesion>()), Times.Once);
    }

    [TestMethod]
    public void Autenticar_TokenNoExiste_DevuelveFalse()
    {
        _repositorio.Setup(r => r.ObtenerTodas()).Returns([]);

        var (exito, sesion) = _logicaSesion.Autenticar("inexistente");

        Assert.IsFalse(exito);
        Assert.IsNull(sesion);
    }

    [TestMethod]
    public void Autenticar_TokenExiste_DevuelveTrue()
    {
        var s = new Sesion { Token = "abc", UsuarioId = Guid.NewGuid() };
        _repositorio.Setup(r => r.ObtenerTodas()).Returns([s]);

        var (exito, sesion) = _logicaSesion.Autenticar("abc");

        Assert.IsTrue(exito);
        Assert.AreSame(s, sesion);
    }

    [TestMethod]
    public void Autorizar_UsuarioNoTieneRol_DevuelveFalse()
    {
        var sesion = new Sesion { UsuarioId = Guid.NewGuid(), Token = "tok" };
        var usuario = new Usuario
        {
            Id = sesion.UsuarioId,
            Nombre = "n",
            Apellido = "a",
            Email = "e@e.com",
            Telefono = "099111222",
            Contrasena = "X",
            Rol = RolUsuario.Cliente
        };
        _logicaUsuario.Setup(x => x.ObtenerUsuario(sesion.UsuarioId)).Returns(usuario);

        var (exito, _) = _logicaSesion.Autorizar(sesion, [RolUsuario.Administrativo]);

        Assert.IsFalse(exito);
    }

    [TestMethod]
    public void Autorizar_UsuarioTieneRol_DevuelveTrue()
    {
        var sesion = new Sesion { UsuarioId = Guid.NewGuid(), Token = "tok" };
        var usuario = new Usuario { Id = sesion.UsuarioId, Rol = RolUsuario.Administrativo };
        _logicaUsuario.Setup(x => x.ObtenerUsuario(sesion.UsuarioId)).Returns(usuario);

        var (exito, retornado) = _logicaSesion.Autorizar(sesion, [RolUsuario.Administrativo]);

        Assert.IsTrue(exito);
        Assert.AreSame(usuario, retornado);
    }
}
