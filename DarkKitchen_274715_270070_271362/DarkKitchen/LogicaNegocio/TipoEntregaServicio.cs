using Dominio;
using Dominio.Excepciones;
using IDataAccess;
using ILogicaNegocio;

namespace LogicaNegocio;

public class TipoEntregaServicio(ITipoDeEntregaRepositorio repositorioEntrega) : ITipoEntregaServicio
{
    private readonly ITipoDeEntregaRepositorio _repositorioEntrega = repositorioEntrega;

    public TipoEntrega CrearTipoEntrega(TipoEntrega tipoEntrega)
    {
        var existente = _repositorioEntrega.ObtenerPorNombre(tipoEntrega.Nombre);
        if(existente != null)
        {
            throw new ExcepcionTipoEntregaInvalido("El tipo de entrega ya existe");
        }

        tipoEntrega.VerificarTipoEntrega();
        return _repositorioEntrega.Agregar(tipoEntrega);
    }

    public TipoEntrega ObtenerTipoEntrega(string? nombre)
    {
        var tipoEncontrado = _repositorioEntrega.ObtenerPorNombre(nombre);
        if(tipoEncontrado == null)
        {
            throw new ExcepcionTipoEntregaInvalido("No se encontró el tipo de entrega");
        }

        return tipoEncontrado;
    }

    public void EliminarTipoEntrega(string? nombre)
    {
        var tipoEncontrado = _repositorioEntrega.ObtenerPorNombre(nombre);
        if(tipoEncontrado == null)
        {
            throw new ExcepcionTipoEntregaInvalido("No se encontró el tipo de entrega");
        }

        _repositorioEntrega.Eliminar(tipoEncontrado);
    }

    public void ModificarTipoEntrega(TipoEntrega tipoEntrega)
    {
        var existente = _repositorioEntrega.Obtener(tipoEntrega.Id);
        if(existente == null)
        {
            throw new ExcepcionTipoEntregaInvalido("No se encontró el tipo de entrega");
        }

        var duplicado = _repositorioEntrega.ObtenerPorNombre(tipoEntrega.Nombre);
        if(duplicado != null && duplicado.Id != tipoEntrega.Id)
        {
            throw new ExcepcionTipoEntregaInvalido("Ya existe un tipo de entrega con ese nombre");
        }

        tipoEntrega.VerificarTipoEntrega();
        _repositorioEntrega.Modificar(tipoEntrega);
    }

    public IEnumerable<TipoEntrega> ObtenerTodos()
    {
        return _repositorioEntrega.ObtenerTodos();
    }
}
