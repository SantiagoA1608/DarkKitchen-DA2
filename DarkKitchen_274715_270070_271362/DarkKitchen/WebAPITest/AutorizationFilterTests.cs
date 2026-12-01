using System.Net;
using Dominio;
using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using WebAPI.Filters;

namespace WebAPITest;

[TestClass]
public class AutorizationFilterTests
{
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private AuthorizationFilterContext _context = null!;
    private Mock<ILogicaSesion> _logicaSesion = null!;
    private AutorizationFilter _attribute = null!;

    [TestInitialize]
    public void Initialize()
    {
        _logicaSesion = new Mock<ILogicaSesion>(MockBehavior.Strict);
        _serviceProviderMock = new Mock<IServiceProvider>(MockBehavior.Strict);

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(ILogicaSesion)))
            .Returns(_logicaSesion.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.RequestServices = _serviceProviderMock.Object;

        _context = new AuthorizationFilterContext(
            new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor()),
            []);

        _attribute = new AutorizationFilter(RolUsuario.Administrativo);
    }

    [TestMethod]
    public void OnAuthorization_SinToken_Retorna401Unauthorized()
    {
        _attribute.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, result.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_TokenVacio_Retorna401Unauthorized()
    {
        _context.HttpContext.Request.Headers["Authorization"] = "   ";

        _attribute.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, result.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_TokenInvalido_Retorna401_YNoAutoriza()
    {
        _context.HttpContext.Request.Headers["Authorization"] = "token";

        _logicaSesion
            .Setup(x => x.Autenticar(It.IsAny<string>()))
            .Returns((false, null as Sesion));

        _attribute.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, result.StatusCode);

        _logicaSesion.Verify(
            x => x.Autorizar(It.IsAny<Sesion>(), It.IsAny<RolUsuario[]>()),
            Times.Never);
    }

    [TestMethod]
    public void OnAuthorization_SinPermiso_Retorna403()
    {
        _context.HttpContext.Request.Headers["Authorization"] = "token";

        var sesion = new Sesion
        {
            Token = "token",
            UsuarioId = Guid.NewGuid()
        };

        _logicaSesion
            .Setup(x => x.Autenticar(It.IsAny<string>()))
            .Returns((true, sesion));

        _logicaSesion
            .Setup(x => x.Autorizar(sesion, new[] { RolUsuario.Administrativo }))
            .Returns((false, default(Usuario)));

        _attribute.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual((int)HttpStatusCode.Forbidden, result.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_UsuarioValido_GuardaUsuario()
    {
        _context.HttpContext.Request.Headers["Authorization"] = "token";

        var sesion = new Sesion
        {
            Token = "token",
            UsuarioId = Guid.NewGuid()
        };
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan Perez Lopez",
            Email = "juan.perez@example.com",
            Telefono = "099123456",
            Contrasena = "Contrasena@Valida1",
            Rol = RolUsuario.Administrativo
        };

        _logicaSesion
            .Setup(x => x.Autenticar(It.IsAny<string>()))
            .Returns((true, sesion));

        _logicaSesion
            .Setup(x => x.Autorizar(sesion, new[] { RolUsuario.Administrativo }))
            .Returns((true, usuario));

        _attribute.OnAuthorization(_context);

        Assert.IsNull(_context.Result);
        Assert.AreEqual(usuario, _context.HttpContext.Items["usuario"]);
    }

    [TestMethod]
    public void OnAuthorization_Excepcion_Retorna500()
    {
        _context.HttpContext.Request.Headers["Authorization"] = "token";

        _logicaSesion
            .Setup(x => x.Autenticar(It.IsAny<string>()))
            .Throws(new Exception());

        _attribute.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, result.StatusCode);
    }
}
