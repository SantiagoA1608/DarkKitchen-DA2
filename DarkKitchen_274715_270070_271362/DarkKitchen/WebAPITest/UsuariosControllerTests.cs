using Dominio;
using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers.Usuarios;
using WebAPI.Controllers.Usuarios.Modelos.Entrada;
using WebAPI.Controllers.Usuarios.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class UsuariosControllerTests
{
    private UsuariosController _usuarioController = null!;
    private Mock<ILogicaUsuario> _logicaUsuario = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _logicaUsuario = new Mock<ILogicaUsuario>(MockBehavior.Strict);
        _usuarioController = new UsuariosController(_logicaUsuario.Object);
    }

    [TestMethod]
    public void AltaUsuario_SeCreaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        var bodyRequest = new AltaUsuarioRequest
        {
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
            Contrasena = usuario.Contrasena,
            Rol = usuario.Rol
        };

        var resultadoEsperado = new AltaUsuarioResponse(usuario);

        _logicaUsuario
            .Setup(logic => logic.CrearUsuario(It.IsAny<Usuario>()))
            .Returns(usuario);

        var result = _usuarioController.AltaUsuario(bodyRequest);
        var createdResult = result.Result as CreatedAtActionResult;
        var objectResult = createdResult?.Value as AltaUsuarioResponse;

        Assert.IsNotNull(createdResult);
        Assert.AreEqual(resultadoEsperado.Email, objectResult.Email);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void Registro_SeCreaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Lucia",
            Apellido = "Fernandez",
            Email = "lucia.fernandez@example.com",
            Telefono = "099654321",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        var bodyRequest = new RegistroRequest
        {
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
            Contrasena = usuario.Contrasena
        };

        _logicaUsuario
            .Setup(logic => logic.RegistrarUsuario(It.IsAny<Usuario>()))
            .Returns(usuario);

        var result = _usuarioController.Registro(bodyRequest);
        var createdResult = result.Result as CreatedAtActionResult;
        var objectResult = createdResult?.Value as RegistroResponse;

        Assert.IsNotNull(createdResult);
        Assert.IsNotNull(objectResult);
        Assert.AreEqual(usuario.Email, objectResult.Email);
        Assert.AreEqual(usuario.Nombre, objectResult.Nombre);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void ObtenerUsuarios_SinFiltros_DevuelveCorrectamente()
    {
        var usuariosEsperados = new List<Usuario>
        {
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = "Juan",
                Apellido = "Perez Lopez",
                Email = "juan.perez@example.com",
                Telefono = "099123456",
                Contrasena = "Contrasena@Valida1",
                Rol = RolUsuario.Cliente
            },
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = "Pedro",
                Apellido = "Rodriguez",
                Email = "pedro.rodriguez@example.com",
                Telefono = "099537289",
                Contrasena = "Contrasena@Valida1",
                Rol = RolUsuario.Administrativo
            }
        }.AsEnumerable();

        _logicaUsuario
            .Setup(logic => logic.ObtenerTodosUsuarios())
            .Returns(usuariosEsperados);

        var result = _usuarioController.ObtenerUsuarios(null, null);
        var okResult = result.Result as OkObjectResult;
        var objectResult = okResult?.Value as ObtenerUsuariosResponse;

        var usuariosResultado = objectResult.Usuarios.ToList();
        Assert.AreEqual(usuariosEsperados.Count(), usuariosResultado.Count);

        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void ObtenerUsuarios_ConFiltros_DevuelveCorrectamente()
    {
        var usuariosEsperados = new List<Usuario>
        {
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
        }.AsEnumerable();

        _logicaUsuario
            .Setup(logic => logic.BuscarUsuarios("Juan", "Perez"))
            .Returns(usuariosEsperados);

        var result = _usuarioController.ObtenerUsuarios("Juan", "Perez");
        var okResult = result.Result as OkObjectResult;
        var objectResult = okResult?.Value as ObtenerUsuariosResponse;

        var usuariosResultado = objectResult.Usuarios.ToList();
        Assert.AreEqual(usuariosEsperados.Count(), usuariosResultado.Count);
        Assert.AreEqual("Juan", usuariosResultado[0].Nombre);
        Assert.AreEqual("Perez", usuariosResultado[0].Apellido);

        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void ObtenerUsuarioPorId_DevuelveCorrectamente()
    {
        var id = Guid.NewGuid();
        var usuarioEsperado = new Usuario
        {
            Id = id,
            Nombre = "Maria",
            Apellido = "Gonzalez",
            Email = "maria.gonzalez@example.com",
            Telefono = "099111222",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };

        _logicaUsuario
            .Setup(logic => logic.ObtenerUsuario(id))
            .Returns(usuarioEsperado);

        var result = _usuarioController.ObtenerUsuario(id);
        var okResult = result.Result as OkObjectResult;
        var objectResult = okResult?.Value as UsuarioDto;

        Assert.IsNotNull(okResult);
        Assert.IsNotNull(objectResult);
        Assert.AreEqual(usuarioEsperado.Id.ToString(), objectResult.Id);
        Assert.AreEqual(usuarioEsperado.Email, objectResult.Email);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void ModificarUsuario_SeModificaCorrectamente()
    {
        var id = Guid.NewGuid();
        var usuarioAutenticado = new Usuario { Id = Guid.NewGuid() };
        _usuarioController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _usuarioController.HttpContext.Items["usuario"] = usuarioAutenticado;

        var bodyRequest = new ModificarUsuarioRequest
        {
            Nombre = "Maria",
            Apellido = "Gonzalez",
            Email = "maria.gonzalez@example.com",
            Telefono = "099111222",
        };

        _logicaUsuario
            .Setup(logic => logic.ModificarUsuario(It.Is<Usuario>(usuario =>
                usuario.Id == id
                && usuario.Nombre == bodyRequest.Nombre
                && usuario.Apellido == bodyRequest.Apellido
                && usuario.Email == bodyRequest.Email
                && usuario.Telefono == bodyRequest.Telefono)));

        var result = _usuarioController.ModificarUsuario(id, bodyRequest);
        var okResult = result as OkResult;

        Assert.IsNotNull(okResult);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void EliminarUsuario_SeEliminaCorrectamente()
    {
        var id = Guid.NewGuid();
        var usuarioAutenticado = new Usuario { Id = Guid.NewGuid() };
        _usuarioController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _usuarioController.HttpContext.Items["usuario"] = usuarioAutenticado;

        _logicaUsuario
            .Setup(logic => logic.EliminarUsuario(id));

        var result = _usuarioController.EliminarUsuario(id);
        var okResult = result as OkResult;

        Assert.IsNotNull(okResult);
        _logicaUsuario.VerifyAll();
    }

    [TestMethod]
    public void ModificarUsuario_UsuarioSeModificaASiMismo_Retorna400()
    {
        var id = Guid.NewGuid();
        var usuarioAutenticado = new Usuario { Id = id };
        _usuarioController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _usuarioController.HttpContext.Items["usuario"] = usuarioAutenticado;

        var bodyRequest = new ModificarUsuarioRequest
        {
            Nombre = "Maria",
            Apellido = "Gonzalez",
            Email = "maria.gonzalez@example.com",
            Telefono = "099111222",
        };

        var result = _usuarioController.ModificarUsuario(id, bodyRequest);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void EliminarUsuario_UsuarioSeEliminaASiMismo_Retorna400()
    {
        var id = Guid.NewGuid();
        var usuarioAutenticado = new Usuario { Id = id };
        _usuarioController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _usuarioController.HttpContext.Items["usuario"] = usuarioAutenticado;

        var result = _usuarioController.EliminarUsuario(id);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }
}
