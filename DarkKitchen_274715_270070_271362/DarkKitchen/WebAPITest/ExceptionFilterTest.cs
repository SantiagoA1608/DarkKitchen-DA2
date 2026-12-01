using Dominio.Excepciones;
using ILogicaNegocio.Excepciones;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using WebAPI.Filters;

namespace WebAPITest;

[TestClass]
public class ExceptionFilterTests
{
    private ExceptionFilter _filter = null!;

    private ExceptionContext BuildContext(Exception exception)
    {
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor());

        return new ExceptionContext(actionContext, [])
        {
            Exception = exception
        };
    }

    [TestInitialize]
    public void Setup()
    {
        _filter = new ExceptionFilter();
    }

    [TestMethod]
    public void OnException_ExcepcionPromocionNoEncontrada_Retorna404()
    {
        var id = Guid.NewGuid();
        var context = BuildContext(new ExcepcionPromocionNoEncontrada(id));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(NotFoundObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionPromocionInvalida_Retorna400()
    {
        var context = BuildContext(new ExcepcionPromocionInvalida("datos invalidos"));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_SinExcepcion_NoModificaContexto()
    {
        var context = BuildContext(null!);

        _filter.OnException(context);

        Assert.IsNull(context.Result);
        Assert.IsFalse(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionProductoNoEncontrado_Retorna404()
    {
        var id = Guid.NewGuid();
        var context = BuildContext(new ExcepcionProductoNoEncontrado(id));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(NotFoundObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionProductoInvalido_Retorna400()
    {
        var context = BuildContext(new ExcepcionProductoInvalido("datos invalidos"));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionUsuarioInvalido_Retorna400()
    {
        var context = BuildContext(new ExcepcionUsuarioInvalido("datos invalidos"));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionObjetoNoEncontrado_Retorna404()
    {
        var context = BuildContext(new ExcepcionObjetoNoEncontrado("objeto no encontrado"));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(NotFoundObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionObjetoYaExiste_Retorna400()
    {
        var context = BuildContext(new ExcepcionObjetoYaExiste("objeto ya existe"));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_ExcepcionPedidoInvalido_Retorna400()
    {
        var context = BuildContext(new ExcepcionPedidoInvalido("datos invalidos"));

        _filter.OnException(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
        Assert.IsTrue(context.ExceptionHandled);
    }
}
