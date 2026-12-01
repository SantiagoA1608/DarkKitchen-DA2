using Dominio;

namespace IDataAccess;

public interface ITipoDeEntregaRepositorio
{
    public TipoEntrega Agregar(TipoEntrega tipoEntrega);

    public TipoEntrega Obtener(Guid id);

    public List<TipoEntrega> ObtenerTodos();

    public void Modificar(TipoEntrega tipoEntrega);

    public void Eliminar(TipoEntrega tipoEntrega);
    public TipoEntrega ObtenerPorNombre(string? nombre);
}
