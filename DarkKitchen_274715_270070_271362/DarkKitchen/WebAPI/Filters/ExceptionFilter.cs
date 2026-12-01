using Dominio.Excepciones;
using ILogicaNegocio.Excepciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPI.Filters;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if(context.Exception is ExcepcionPromocionNoEncontrada ex)
        {
            context.Result = new NotFoundObjectResult(new { mensaje = ex.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionPromocionInvalida ex2)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = ex2.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionProductoNoEncontrado ex3)
        {
            context.Result = new NotFoundObjectResult(new { mensaje = ex3.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionProductoInvalido ex4)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = ex4.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionPedidoInvalido exPedido)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = exPedido.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionUsuarioInvalido ex5)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = ex5.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionObjetoNoEncontrado ex6)
        {
            context.Result = new NotFoundObjectResult(new { mensaje = ex6.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionObjetoYaExiste ex7)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = ex7.Message });
            context.ExceptionHandled = true;
        }
        else if(context.Exception is ExcepcionTipoEntregaInvalido ex8)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = ex8.Message });
            context.ExceptionHandled = true;
        }
    }
}
