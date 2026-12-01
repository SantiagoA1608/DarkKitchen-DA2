namespace Dominio;

public class RegistroAuditoria
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string? NombreEntidad { get; set; }
    public Guid IdEntidad { get; set; }
    public string? DescripcionCambio { get; set; }
    public string? UsuarioResponsable { get; set; }
}
