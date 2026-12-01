using DataAccess.Contexto;
using Dominio;
using IDataAccess;

namespace DataAccess;

public class AuditoriaRepositorio(AppDbContext context) : IAuditoriaRepositorio
{
    private readonly AppDbContext _context = context;

    public void Agregar(RegistroAuditoria registro)
    {
        _context.RegistrosAuditoria.Add(registro);
        _context.SaveChanges();
    }

    public IEnumerable<RegistroAuditoria> ObtenerPorFiltros(
        DateTime fechaDesde,
        DateTime fechaHasta,
        string nombreEntidad,
        Guid? idEntidad)
    {
        var query = _context.RegistrosAuditoria.AsQueryable();

        query = query.Where(r => r.FechaHora >= fechaDesde && r.FechaHora <= fechaHasta);
        query = query.Where(r => r.NombreEntidad == nombreEntidad);

        if(idEntidad.HasValue)
        {
            query = query.Where(r => r.IdEntidad == idEntidad.Value);
        }

        return query.ToList();
    }
}
