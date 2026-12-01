using Dominio;
using Dominio.Excepciones;
using IDataAccess;
using ILogicaNegocio;

namespace LogicaNegocio;

public class PromocionServicio(IPromocionRepositorio repositorio, IAuditoriaRepositorio auditoriaRepositorio) : IPromocionServicio
{
    private readonly IPromocionRepositorio _repositorio = repositorio;
    private readonly IAuditoriaRepositorio _auditoriaRepositorio = auditoriaRepositorio;

    public Promocion Agregar(Promocion promocion, string emailUsuario)
    {
        promocion.ValidarNombre();
        promocion.ValidarFechas();
        promocion.ValidarPorcentaje();

        var result = _repositorio.Agregar(promocion);

        _auditoriaRepositorio.Agregar(new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PROMOCION",
            IdEntidad = result.Id,
            DescripcionCambio = $"Promoción creada: nombre '{promocion.Nombre}', " +
                                $"descuento '{promocion.PorcentajeDescuento}%'",
            UsuarioResponsable = emailUsuario
        });

        return result;
    }

    public Promocion Obtener(Guid id)
    {
        var promocion = _repositorio.Obtener(id);
        if(promocion == null)
        {
            throw new ExcepcionPromocionNoEncontrada(id);
        }

        return promocion;
    }

    public IEnumerable<Promocion> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public IEnumerable<Promocion> ObtenerVigentes(DateTime fecha)
    {
        return _repositorio.ObtenerVigentes(fecha);
    }

    public void Modificar(Promocion promocion, string emailUsuario)
    {
        var existente = _repositorio.Obtener(promocion.Id)
                        ?? throw new ExcepcionPromocionNoEncontrada(promocion.Id);

        promocion.ValidarNombre();
        promocion.ValidarFechas();
        promocion.ValidarPorcentaje();

        _auditoriaRepositorio.Agregar(new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PROMOCION",
            IdEntidad = promocion.Id,
            DescripcionCambio = $"Promoción modificada: nombre anterior '{existente.Nombre}' " +
                                $"nuevo '{promocion.Nombre}', " +
                                $"descuento anterior '{existente.PorcentajeDescuento}%' " +
                                $"nuevo '{promocion.PorcentajeDescuento}%'",
            UsuarioResponsable = emailUsuario
        });

        _repositorio.Modificar(promocion);
    }

    public void AgregarProducto(Guid promocionId, Guid productoId)
    {
        var promocion = _repositorio.Obtener(promocionId);
        if(promocion == null)
        {
            throw new ExcepcionPromocionNoEncontrada(promocionId);
        }

        if(promocion.Productos.Any(p => p.Id == productoId))
        {
            throw new ExcepcionPromocionInvalida("El producto ya está asociado a esta promoción");
        }

        var hayConflicto = _repositorio.ObtenerTodos()
            .Where(p => p.Id != promocionId)
            .Where(p => p.Productos.Any(prod => prod.Id == productoId))
            .Any(p => p.FechaDesde <= promocion.FechaHasta && p.FechaHasta >= promocion.FechaDesde);

        if(hayConflicto)
        {
            throw new ExcepcionPromocionInvalida("El producto ya tiene una promoción vigente en ese período");
        }

        _repositorio.AgregarProducto(promocionId, productoId);
    }

    public void QuitarProducto(Guid promocionId, Guid productoId)
    {
        var promocion = _repositorio.Obtener(promocionId);
        if(promocion == null)
        {
            throw new ExcepcionPromocionNoEncontrada(promocionId);
        }

        _repositorio.QuitarProducto(promocionId, productoId);
    }
}
