namespace Dominio.Excepciones;

public class ExcepcionPromocionNoEncontrada(Guid id)
    : Exception($"La promoción con id {id} no existe.")
{
}
