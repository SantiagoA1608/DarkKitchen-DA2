namespace ILogicaNegocio.Modelos;

public class VentasClienteDto
{
    public Guid ClienteId { get; set; }
    public string? NombreCliente { get; set; } = string.Empty;
    public int TotalGastado { get; set; }
}
