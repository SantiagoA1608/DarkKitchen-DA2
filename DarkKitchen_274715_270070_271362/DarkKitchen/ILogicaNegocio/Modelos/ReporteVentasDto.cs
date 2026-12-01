namespace ILogicaNegocio.Modelos;

public class ReporteVentasDto
{
    public List<VentasMensualesDto> Meses { get; set; } = [];
    public int TotalGeneral { get; set; }
}
