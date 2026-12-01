namespace WebAPI.Controllers.TipoEntrega.Modelos.Salida;

public class TipoEntregaResponse(Dominio.TipoEntrega tipoEntrega)
{
    public Guid Id { get; set; } = tipoEntrega.Id;
    public string Nombre { get; set; } = tipoEntrega.Nombre;
    public int? Precio { get; set; } = tipoEntrega.Precio;
}
