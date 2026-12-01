using Dominio;

namespace WebAPI.Controllers.Sesiones.Modelos.Salida;

public class CrearSesionResponse(Sesion sesion)
{
    public string Token { get; set; } = sesion.Token;
}
