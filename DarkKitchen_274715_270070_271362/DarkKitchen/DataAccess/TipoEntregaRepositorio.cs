using DataAccess.Contexto;
using Dominio;
using Dominio.Excepciones;
using IDataAccess;

namespace DataAccess;

public class TipoEntregaRepositorio(AppDbContext context) : ITipoDeEntregaRepositorio
{
    private readonly AppDbContext _context = context;

    public TipoEntrega Agregar(TipoEntrega tipoEntrega)
    {
        _context.TiposEntrega.Add(tipoEntrega);
        _context.SaveChanges();
        return tipoEntrega;
    }

    public TipoEntrega Obtener(Guid id)
    {
        return _context.TiposEntrega.Find(id);
    }

    public List<TipoEntrega> ObtenerTodos()
    {
        return _context.TiposEntrega.ToList();
    }

    public void Modificar(TipoEntrega tipoEntrega)
    {
        var tipoEntregaExistente = _context.TiposEntrega.Find(tipoEntrega.Id);
        if(tipoEntregaExistente == null)
        {
            throw new ExcepcionTipoEntregaInvalido("No se ha encontrado el registro");
        }

        _context.Entry(tipoEntregaExistente).CurrentValues.SetValues(tipoEntrega);
        _context.SaveChanges();
    }

    public void Eliminar(TipoEntrega tipoEntrega)
    {
        var tipoEntregaAEliminar = _context.TiposEntrega.Find(tipoEntrega.Id);
        if(tipoEntregaAEliminar == null)
        {
            throw new ExcepcionTipoEntregaInvalido("No se encontró el tipo de entrega");
        }

        _context.TiposEntrega.Remove(tipoEntrega);
        _context.SaveChanges();
    }

    public TipoEntrega ObtenerPorNombre(string? nombre)
    {
        return _context.TiposEntrega.FirstOrDefault(te => te.Nombre == nombre);
    }
}
