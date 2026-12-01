namespace Dominio.Excepciones;

public class ExcepcionProductoNoEncontrado(Guid id)
    : Exception($"El producto con id {id} no existe.")
{
}
