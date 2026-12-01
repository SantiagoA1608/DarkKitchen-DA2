using Dominio;

namespace WebAPI.Controllers.Promociones.Modelos.Salida;

public class ProductoResumenResponse(Producto producto)
{
    public Guid Id { get; set; } = producto.Id;
    public string? Codigo { get; set; } = producto.Codigo;
    public string? Nombre { get; set; } = producto.Nombre;
}
