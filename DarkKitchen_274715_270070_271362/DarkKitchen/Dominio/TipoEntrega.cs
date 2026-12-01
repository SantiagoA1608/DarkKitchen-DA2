using Dominio.Excepciones;

namespace Dominio;

public class TipoEntrega
{
    public Guid Id { get; set; }
    public int? Precio { get; set; }
    public string? Nombre { get; set; }
    public void VerificarTipoEntrega()
    {
        if(Precio < 0)
        {
            throw new ExcepcionTipoEntregaInvalido("El precio de envio no puede ser 0 o nergativo");
        }

        if(string.IsNullOrEmpty(Nombre))
        {
            throw new ExcepcionTipoEntregaInvalido("El nombre no puede estar vacio");
        }
    }
}
