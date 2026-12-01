using Dominio;

namespace WebAPI.Controllers.Promociones.Modelos.Entrada;

public class PromocionRequest
{
    public string? Nombre { get; set; }
    public DateTime FechaDesde { get; set; }
    public DateTime FechaHasta { get; set; }
    public int PorcentajeDescuento { get; set; }

    public Promocion ToEntity()
    {
        return new Promocion
        {
            Nombre = Nombre,
            FechaDesde = FechaDesde,
            FechaHasta = FechaHasta,
            PorcentajeDescuento = PorcentajeDescuento
        };
    }
}
