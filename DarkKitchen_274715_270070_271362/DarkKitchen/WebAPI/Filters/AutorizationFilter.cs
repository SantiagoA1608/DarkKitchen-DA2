using System.Net;
using Dominio.Enums;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPI.Filters;

public class AutorizationFilter(params RolUsuario[] rolesNecesarios) : Attribute, IAuthorizationFilter
{
    private const string HEADER_AUTH = "Authorization";
    private readonly RolUsuario[] _rolesNecesarios = rolesNecesarios;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        try
        {
            var headers = context.HttpContext.Request.Headers;
            var token = headers[HEADER_AUTH].ToString();

            if(string.IsNullOrWhiteSpace(token))
            {
                context.Result =
                    new ObjectResult(new { InnerCode = "Unauthenticated", Message = "Falta autenticación" })
                    {
                        StatusCode = (int)HttpStatusCode.Unauthorized
                    };
                return;
            }

            var logicaSesion = context.HttpContext.RequestServices.GetRequiredService<ILogicaSesion>();

            var (authExitoso, sesion) = logicaSesion.Autenticar(token);
            if(!authExitoso)
            {
                context.Result =
                    new ObjectResult(new { InnerCode = "Unauthorized", Message = "Token inválido, autenticacion fallida" })
                    {
                        StatusCode = (int)HttpStatusCode.Unauthorized
                    };
                return;
            }

            var (authzExitoso, usuario) = logicaSesion.Autorizar(sesion!, _rolesNecesarios);
            if(!authzExitoso)
            {
                context.Result = new ObjectResult(new
                {
                    InnerCode = "Forbidden",
                    Message = "No esta autorizado para acceder al recurso"
                })
                { StatusCode = (int)HttpStatusCode.Forbidden };
                return;
            }

            context.HttpContext.Items.Add("usuario", usuario);
        }
        catch(Exception)
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "InternalError",
                Message = "Error interno ocurrido al procesar la peticion"
            })
            { StatusCode = (int)HttpStatusCode.InternalServerError };
        }
    }
}
