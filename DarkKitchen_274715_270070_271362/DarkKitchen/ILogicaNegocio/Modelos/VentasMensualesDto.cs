namespace ILogicaNegocio.Modelos;

public class VentasMensualesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public List<VentasClienteDto> Clientes { get; set; } = [];
    public int TotalMes { get; set; }
}
