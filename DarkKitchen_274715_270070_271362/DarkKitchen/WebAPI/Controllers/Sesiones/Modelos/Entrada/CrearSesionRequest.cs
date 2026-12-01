namespace WebAPI.Controllers.Sesiones.Modelos.Entrada;

public class CrearSesionRequest
{
    public required string Email { get; set; }
    public required string Contrasena { get; set; }
}
