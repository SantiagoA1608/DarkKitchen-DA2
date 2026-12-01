using ILogicaNegocio.Modelos;

namespace ILogicaNegocio;

public interface IImportadorManager
{
    IEnumerable<ImportadorDisponibleDto> ObtenerImportadoresDisponibles();
    IImportador ObtenerImportador(string nombre);
}
