using Dominio;

namespace IDataAccess;

public interface IAuditoriaRepositorio
{
    void Agregar(RegistroAuditoria registro);
    IEnumerable<RegistroAuditoria> ObtenerPorFiltros(
        DateTime fechaDesde,
        DateTime fechaHasta,
        string nombreEntidad,
        Guid? idEntidad);
}
