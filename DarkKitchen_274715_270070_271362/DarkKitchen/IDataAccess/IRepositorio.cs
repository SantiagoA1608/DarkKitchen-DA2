namespace IDataAccess;

public interface IRepositorio<T>
    where T : class
{
    T Agregar(T entidad);
    T? Obtener(Guid id);
    IEnumerable<T> ObtenerTodos();
    void Modificar(T entidad);
    void Eliminar(Guid id);
}
