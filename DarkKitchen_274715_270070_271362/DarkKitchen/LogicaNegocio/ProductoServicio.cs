using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using IDataAccess;
using ILogicaNegocio;

namespace LogicaNegocio;

public class ProductoServicio(IProductoRepositorio repositorio, IAuditoriaRepositorio auditoriaRepositorio, IImportadorManager importadorManager) : IProductoServicio
{
    private readonly IProductoRepositorio _repositorio = repositorio;
    private readonly IAuditoriaRepositorio _auditoriaRepositorio = auditoriaRepositorio;
    private readonly IImportadorManager _importadorManager = importadorManager;

    public Producto Agregar(Producto producto, string emailUsuario)
    {
        producto.ValidarNombre();
        producto.ValidarCodigo();
        producto.ValidarDescripcion();
        producto.ValidarImagenes();

        var existente = _repositorio.ObtenerPorCodigo(producto.Codigo!);
        if(existente != null)
        {
            throw new ExcepcionProductoInvalido("Ya existe un producto con ese código.");
        }

        var result = _repositorio.Agregar(producto);

        _auditoriaRepositorio.Agregar(new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = result.Id,
            DescripcionCambio = $"Producto creado: nombre '{producto.Nombre}', código '{producto.Codigo}'",
            UsuarioResponsable = emailUsuario
        });

        return result;
    }

    public Producto Obtener(Guid id)
    {
        var producto = _repositorio.Obtener(id);
        if(producto == null)
        {
            throw new ExcepcionProductoNoEncontrado(id);
        }

        return producto;
    }

    public IEnumerable<Producto> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public IEnumerable<Producto> ObtenerActivos(string? lineaProducto,
        CategoriaProducto? categoria,
        string? nombre)
    {
        return _repositorio.ObtenerPorFiltros(lineaProducto, categoria, nombre)
            .Where(p => p.EstadoActivo);
    }

    public IEnumerable<Producto> ObtenerPorFiltros(string? lineaProducto,
        CategoriaProducto? categoria,
        string? nombre)
    {
        return _repositorio.ObtenerPorFiltros(lineaProducto, categoria, nombre);
    }

    public void Modificar(Producto producto, string emailUsuario)
    {
        var existente = _repositorio.Obtener(producto.Id)
                        ?? throw new ExcepcionProductoNoEncontrado(producto.Id);

        producto.ValidarNombre();
        producto.ValidarCodigo();
        producto.ValidarDescripcion();
        producto.ValidarImagenes();

        _auditoriaRepositorio.Agregar(new RegistroAuditoria
        {
            Id = Guid.NewGuid(),
            FechaHora = DateTime.Now,
            NombreEntidad = "PRODUCTO",
            IdEntidad = producto.Id,
            DescripcionCambio = $"Producto modificado: nombre anterior '{existente.Nombre}' " +
                                $"nuevo '{producto.Nombre}', " +
                                $"precio anterior '{existente.Precio}' nuevo '{producto.Precio}'",
            UsuarioResponsable = emailUsuario
        });

        _repositorio.Modificar(producto);
    }

    public IEnumerable<Producto> ImportarProductos(string nombreImportador, Stream archivo, string emailUsuario)
    {
        var importador = _importadorManager.ObtenerImportador(nombreImportador);
        var productos = importador.Importar(archivo).ToList();

        foreach(var producto in productos)
        {
            producto.ValidarNombre();
            producto.ValidarCodigo();
            producto.ValidarDescripcion();
            producto.ValidarImagenes();

            var existente = _repositorio.ObtenerPorCodigo(producto.Codigo!);
            if(existente != null)
            {
                throw new ExcepcionProductoInvalido($"Ya existe un producto con el código '{producto.Codigo}'.");
            }
        }

        var guardados = new List<Producto>();
        foreach(var producto in productos)
        {
            var guardado = _repositorio.Agregar(producto);

            _auditoriaRepositorio.Agregar(new RegistroAuditoria
            {
                Id = Guid.NewGuid(),
                FechaHora = DateTime.Now,
                NombreEntidad = "PRODUCTO",
                IdEntidad = guardado.Id,
                DescripcionCambio = $"Producto importado: nombre '{producto.Nombre}', código '{producto.Codigo}' (importador: {nombreImportador})",
                UsuarioResponsable = emailUsuario
            });

            guardados.Add(guardado);
        }

        return guardados;
    }
}
