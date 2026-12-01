using Dominio;

namespace ILogicaNegocio;

public interface ITipoEntregaServicio
{
    TipoEntrega CrearTipoEntrega(TipoEntrega tipoEntrega);
    TipoEntrega ObtenerTipoEntrega(string? nombre);
    void EliminarTipoEntrega(string? nombre);
    void ModificarTipoEntrega(TipoEntrega tipoEntrega);
    IEnumerable<TipoEntrega> ObtenerTodos();
}
