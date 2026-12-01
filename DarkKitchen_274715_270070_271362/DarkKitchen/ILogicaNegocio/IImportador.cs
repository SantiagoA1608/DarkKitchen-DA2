using Dominio;

namespace ILogicaNegocio;

public interface IImportador
{
    string Nombre { get; }
    string Descripcion { get; }
    IEnumerable<Producto> Importar(Stream archivo);
}
