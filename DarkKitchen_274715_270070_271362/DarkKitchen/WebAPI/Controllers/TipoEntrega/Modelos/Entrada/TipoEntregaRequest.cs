namespace WebAPI.Controllers.TipoEntrega.Modelos.Entrada;

public class TipoEntregaRequest
{
    public string? Nombre { get; set; } = string.Empty;
    public int? Precio { get; set; }

    public Dominio.TipoEntrega ToEntity()
    {
        return new Dominio.TipoEntrega()
        {
            Id = Guid.NewGuid(),
            Nombre = Nombre,
            Precio = Precio
        };
    }
}
