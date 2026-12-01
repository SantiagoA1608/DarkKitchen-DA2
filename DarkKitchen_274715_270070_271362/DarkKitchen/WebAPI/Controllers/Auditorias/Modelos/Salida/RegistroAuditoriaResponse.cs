using Dominio;

namespace WebAPI.Controllers.Auditorias.Modelos.Salida;

public class RegistroAuditoriaResponse(RegistroAuditoria registro)
{
    public Guid Id { get; set; } = registro.Id;
    public DateTime FechaHora { get; set; } = registro.FechaHora;
    public string? NombreEntidad { get; set; } = registro.NombreEntidad;
    public Guid IdEntidad { get; set; } = registro.IdEntidad;
    public string? DescripcionCambio { get; set; } = registro.DescripcionCambio;
    public string? UsuarioResponsable { get; set; } = registro.UsuarioResponsable;
}
