using Dominio;

namespace WebAPI.Controllers.Promociones.Modelos.Salida;

public class PromocionResponse(Promocion promocion)
{
    public Guid Id { get; set; } = promocion.Id;
    public string? Nombre { get; set; } = promocion.Nombre;
    public DateTime FechaDesde { get; set; } = promocion.FechaDesde;
    public DateTime FechaHasta { get; set; } = promocion.FechaHasta;
    public int PorcentajeDescuento { get; set; } = promocion.PorcentajeDescuento;
    public ICollection<ProductoResumenResponse> Productos { get; set; } =
        promocion.Productos.Select(p => new ProductoResumenResponse(p)).ToList();
}
