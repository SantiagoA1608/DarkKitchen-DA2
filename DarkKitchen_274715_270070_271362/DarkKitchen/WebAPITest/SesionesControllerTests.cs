using Dominio;
using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers.Sesiones;
using WebAPI.Controllers.Sesiones.Modelos.Entrada;
using WebAPI.Controllers.Sesiones.Modelos.Salida;

namespace WebAPITest;

[TestClass]
public class SesionesControllerTests
{
    private SesionesController _controller = null!;
    private Mock<ILogicaSesion> _logicaSesion = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _logicaSesion = new Mock<ILogicaSesion>(MockBehavior.Strict);
        _controller = new SesionesController(_logicaSesion.Object);
    }

    [TestMethod]
    public void CrearSesion_SeCreaCorrectamente()
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Cliente
        };
        var token = Guid.NewGuid().ToString();
        var sesionEsperada = new Sesion
        {
            Id = Guid.NewGuid(),
            Token = token,
            UsuarioId = usuario.Id,
        };

        var bodyRequest = new CrearSesionRequest { Email = usuario.Email, Contrasena = usuario.Contrasena };

        _logicaSesion.Setup(logica => logica.CrearSesion(usuario.Email, usuario.Contrasena)).Returns(sesionEsperada);

        var resultado = _controller.CrearSesion(bodyRequest);
        var okResult = resultado.Result as OkObjectResult;
        var objectResult = okResult.Value as CrearSesionResponse;

        Assert.IsNotNull(objectResult);
        Assert.AreEqual(token, objectResult.Token);
        _logicaSesion.VerifyAll();
    }

    [TestMethod]
    public void ObtenerUsuarioActual_TokenValido_Retorna200ConRolYUsuarioId()
    {
        var usuarioId = Guid.NewGuid();
        var token = "token-valido";
        var sesion = new Sesion { Id = Guid.NewGuid(), Token = token, UsuarioId = usuarioId };
        var usuario = new Usuario
        {
            Id = usuarioId,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            Telefono = "099123456",
            Contrasena = "Pass!1234",
            Rol = RolUsuario.Administrativo
        };

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Request.Headers["Authorization"] = token;

        _logicaSesion.Setup(l => l.Autenticar(token)).Returns((true, sesion));
        _logicaSesion.Setup(l => l.Autorizar(sesion, Array.Empty<RolUsuario>())).Returns((true, usuario));

        var resultado = _controller.ObtenerUsuarioActual();
        var okResult = resultado as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
    }

    [TestMethod]
    public void ObtenerUsuarioActual_TokenVacio_Retorna401()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        var resultado = _controller.ObtenerUsuarioActual();

        Assert.IsInstanceOfType(resultado, typeof(UnauthorizedResult));
    }

    [TestMethod]
    public void ObtenerUsuarioActual_TokenInvalido_Retorna401()
    {
        var token = "token-invalido";
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Request.Headers["Authorization"] = token;

        _logicaSesion.Setup(l => l.Autenticar(token)).Returns((false, null));

        var resultado = _controller.ObtenerUsuarioActual();

        Assert.IsInstanceOfType(resultado, typeof(UnauthorizedResult));
    }
}
