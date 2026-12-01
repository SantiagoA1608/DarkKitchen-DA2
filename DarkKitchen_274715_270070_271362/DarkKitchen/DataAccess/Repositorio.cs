using DataAccess.Contexto;
using IDataAccess;

namespace DataAccess;

public class Repositorio<T>(AppDbContext context) : IRepositorio<T>
    where T : class
{
    private readonly AppDbContext _context = context;
    protected AppDbContext Contexto => _context;

    public virtual T Agregar(T entidad)
    {
        Contexto.Set<T>().Add(entidad);
        Contexto.SaveChanges();
        return entidad;
    }

    public virtual T? Obtener(Guid id)
    {
        return Contexto.Set<T>().Find(id);
    }

    public virtual IEnumerable<T> ObtenerTodos()
    {
        return Contexto.Set<T>().ToList();
    }

    public virtual void Modificar(T entidad)
    {
        var entidadExistente = ObtenerEntidadExistente(entidad);
        if(entidadExistente == null)
        {
            return;
        }

        Contexto.Entry(entidadExistente).CurrentValues.SetValues(entidad);
        Contexto.SaveChanges();
    }

    public virtual void Eliminar(Guid id)
    {
        var entidad = Obtener(id);
        if(entidad == null)
        {
            return;
        }

        Contexto.Set<T>().Remove(entidad);
        Contexto.SaveChanges();
    }

    private T? ObtenerEntidadExistente(T entidad)
    {
        var clavePrimaria = Contexto.Model.FindEntityType(typeof(T))?.FindPrimaryKey();
        if(clavePrimaria == null)
        {
            return null;
        }

        var valoresClave = clavePrimaria.Properties
            .Select(propiedad => propiedad.PropertyInfo?.GetValue(entidad))
            .ToArray();

        return valoresClave.Any(valor => valor == null)
            ? null
            : Contexto.Set<T>().Find(valoresClave);
    }
}
