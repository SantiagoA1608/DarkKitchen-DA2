using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using IDataAccess;
using ILogicaNegocio;
using ILogicaNegocio.Excepciones;
using ILogicaNegocio.Modelos;

namespace LogicaNegocio;

public class PedidoServicio(
    IPedidoRepositorio repositorioPedido,
    IPromocionServicio promocionServicio,
    IUsuarioRepositorio usuarioRepositorio,
    IProductoRepositorio productoRepositorio,
    ITipoDeEntregaRepositorio tipoDeEntregaRepositorio) : IPedidoServicio
{
    private const int IVA = 22;
    private readonly IPedidoRepositorio _repositorioPedido = repositorioPedido;
    private readonly IPromocionServicio _promocionServicio = promocionServicio;
    private readonly IUsuarioRepositorio _usuarioRepositorio = usuarioRepositorio;
    private readonly IProductoRepositorio _productoRepositorio = productoRepositorio;
    private readonly ITipoDeEntregaRepositorio _tipoDeEntregaRepositorio = tipoDeEntregaRepositorio;

    public Pedido CrearPedido(Pedido pedido)
    {
        foreach(var item in pedido.ListaItems ?? [])
        {
            var prod = _productoRepositorio.Obtener(item.ProductoId);
            if(prod == null)
            {
                throw new ExcepcionObjetoNoEncontrado($"El producto con ID {item.ProductoId} no existe");
            }

            item.Producto = prod;
        }

        if(pedido.TipoEntregaId.HasValue)
        {
            var entrega = _tipoDeEntregaRepositorio.Obtener(pedido.TipoEntregaId.Value);
            if(entrega == null)
            {
                throw new ExcepcionObjetoNoEncontrado("El tipo de entrega especificado no existe");
            }

            pedido.TipoEntrega = entrega;
        }

        pedido.Estado = EstadoPedido.Pendiente;
        pedido.FechaUltimoCambioEstado = pedido.FechaPedido;
        pedido.ValidarTodo();
        _repositorioPedido.Agregar(pedido);

        CalcularPrecioTotalConPromocionesEIVA(pedido.Id);

        return pedido;
    }

    public Pedido ConsultarPedidoAsAdmin(Guid pedidoId)
    {
        var pedido = _repositorioPedido.Obtener(pedidoId);
        var pedidoSalida = new Pedido
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            FechaPedido = pedido.FechaPedido,
            FechaUltimoCambioEstado = pedido.FechaUltimoCambioEstado,
            PrecioTotal = pedido.PrecioTotal,
            Estado = pedido.Estado,
            ListaItems = pedido.ListaItems
        };
        return pedidoSalida;
    }

    public List<Pedido> ConsultaPedidosComoCliente(DateTime fechaComienzo, DateTime fechaHasta, Guid clienteID)
    {
        var pedidosReturn = _repositorioPedido.ObtenerTodosPedidosComoCliente(clienteID)
            .Where(p => p.FechaPedido >= fechaComienzo && p.FechaPedido <= fechaHasta)
            .ToList();
        return pedidosReturn;
    }

    public void EliminarPedido(Guid pedidoId)
    {
        if(_repositorioPedido.Obtener(pedidoId) == null)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido que se intenta eliminar no existe");
        }

        _repositorioPedido.Eliminar(pedidoId);
    }

    public void ActualizarAPreparado(Guid idPedido)
    {
        var pedido = _repositorioPedido.Obtener(idPedido);
        if(pedido.Estado != EstadoPedido.Pendiente && pedido.Estado != EstadoPedido.Demorado)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido tiene que tener estado pendiente o demorado");
        }

        pedido.Estado = EstadoPedido.Preparado;
        pedido.FechaUltimoCambioEstado = DateTime.Now;
        _repositorioPedido.Modificar(pedido);
    }

    public void CancelarPedido(Guid pedidoId)
    {
        var pedido = _repositorioPedido.Obtener(pedidoId);
        if(pedido == null || (pedido.Estado != EstadoPedido.Pendiente && pedido.Estado != EstadoPedido.Demorado))
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido tiene que tener estado pendiente o demorado");
        }

        pedido.Estado = EstadoPedido.Cancelado;
        pedido.FechaUltimoCambioEstado = DateTime.Now;
        _repositorioPedido.Modificar(pedido);
    }

    public void ActualizarAEnCamino(Guid idPedido)
    {
        var pedido = _repositorioPedido.Obtener(idPedido);
        if(pedido == null || pedido.Estado != EstadoPedido.Preparado)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido tiene que tener estado preparado");
        }

        pedido.Estado = EstadoPedido.EnCamino;
        pedido.FechaUltimoCambioEstado = DateTime.Now;
        _repositorioPedido.Modificar(pedido);
    }

    public void EntregarPedido(Guid idPedido)
    {
        var pedido = _repositorioPedido.Obtener(idPedido);
        if(pedido == null || pedido.Estado != EstadoPedido.EnCamino)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido tiene que tener estado en camino");
        }

        pedido.Estado = EstadoPedido.Entregado;
        pedido.FechaUltimoCambioEstado = DateTime.Now;
        _repositorioPedido.Modificar(pedido);
    }

    public int CalcularPrecioTotalConPromocionesEIVA(Guid idPedido)
    {
        var pedido = _repositorioPedido.Obtener(idPedido);
        if(pedido == null)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido no existe");
        }

        var promocionesVigentes = _promocionServicio.ObtenerVigentes(pedido.FechaPedido ?? DateTime.Now);

        var precioSinDescuento = pedido.ListaItems?.Sum(item => item.Producto?.Precio * item.Cantidad ?? 0) ?? 0;
        var descuentoTotal = 0;

        foreach(var item in pedido.ListaItems ?? [])
        {
            var promocionesProducto = promocionesVigentes.Where(p => p.Productos.Any(prod => prod.Id == item.Producto.Id)).ToList();
            if(promocionesProducto.Any())
            {
                var mayorDescuento = promocionesProducto.Max(p => p.PorcentajeDescuento);
                var precioItem = item.Producto.Precio * item.Cantidad ?? 0;
                descuentoTotal += (precioItem * mayorDescuento) / 100;
            }
        }

        var precioConDescuento = precioSinDescuento - descuentoTotal;
        var precioConIVA = precioConDescuento + ((precioConDescuento * IVA) / 100);
        var costoEnvio = pedido.TipoEntrega?.Precio ?? 0;
        var precioFinal = precioConIVA + costoEnvio;
        pedido.PrecioTotal = (int)precioFinal;
        _repositorioPedido.Modificar(pedido);
        return precioFinal;
    }

    public Pedido ObtenerPedido(Guid pedidoId)
    {
        var pedido = _repositorioPedido.Obtener(pedidoId);
        if(pedido == null)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido no existe");
        }

        return pedido;
    }

    public IEnumerable<ProductoMasVendidoDto> ObtenerTop5ProductosMasVendidos(DateTime fechaDesde, DateTime fechaHasta)
    {
        var fechaDesdeNormalizada = fechaDesde.Date;
        var fechaHastaNormalizada = fechaHasta.Date.AddDays(1).AddTicks(-1);

        return _repositorioPedido.ObtenerTop5ProductosMasVendidos(fechaDesdeNormalizada, fechaHastaNormalizada)
            .Select(producto => new ProductoMasVendidoDto
            {
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                Cantidad = producto.Cantidad,
                LinksImagenes = producto.LinksImagenes
            });
    }

    public ReporteVentasDto ObtenerReporteVentas(DateTime? fechaDesde, DateTime? fechaHasta)
    {
        ValidarRangoFechas(fechaDesde, fechaHasta);

        var pedidosEntregados = _repositorioPedido.ObtenerTodos()
            .Where(p => p.Estado == EstadoPedido.Entregado)
            .Where(p => p.ClienteId.HasValue && p.FechaPedido.HasValue);

        if(fechaDesde.HasValue)
        {
            pedidosEntregados = pedidosEntregados
                .Where(p => p.FechaPedido!.Value >= fechaDesde.Value.Date);
        }

        if(fechaHasta.HasValue)
        {
            var fechaHastaInclusiva = fechaHasta.Value.Date.AddDays(1).AddTicks(-1);
            pedidosEntregados = pedidosEntregados
                .Where(p => p.FechaPedido!.Value <= fechaHastaInclusiva);
        }

        var pedidosEntregadosList = pedidosEntregados.ToList();
        var clientesIds = pedidosEntregadosList
            .Select(p => p.ClienteId!.Value)
            .Distinct()
            .ToList();

        var nombresPorCliente = clientesIds.ToDictionary(
            id => id,
            ObtenerNombreCliente);

        var meses = pedidosEntregadosList
            .GroupBy(p => new
            {
                Anio = p.FechaPedido!.Value.Year,
                Mes = p.FechaPedido.Value.Month
            })
            .OrderBy(grupo => grupo.Key.Anio)
            .ThenBy(grupo => grupo.Key.Mes)
            .Select(grupoMes => new VentasMensualesDto
            {
                Anio = grupoMes.Key.Anio,
                Mes = grupoMes.Key.Mes,
                Clientes = grupoMes
                    .GroupBy(p => p.ClienteId!.Value)
                    .OrderBy(grupoCliente => grupoCliente.Key)
                    .Select(grupoCliente => new VentasClienteDto
                    {
                        ClienteId = grupoCliente.Key,
                        NombreCliente = nombresPorCliente.TryGetValue(grupoCliente.Key, out var nombre)
                            ? nombre
                            : string.Empty,
                        TotalGastado = grupoCliente.Sum(p => p.PrecioTotal)
                    })
                    .ToList(),
                TotalMes = grupoMes.Sum(p => p.PrecioTotal)
            })
            .ToList();

        return new ReporteVentasDto
        {
            Meses = meses,
            TotalGeneral = meses.Sum(m => m.TotalMes)
        };
    }

    private static void ValidarRangoFechas(DateTime? fechaDesde, DateTime? fechaHasta)
    {
        if(fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde.Value > fechaHasta.Value)
        {
            throw new ExcepcionPedidoInvalido("La fecha desde no puede ser posterior a la fecha hasta.");
        }
    }

    private string ObtenerNombreCliente(Guid clienteId)
    {
        var usuario = _usuarioRepositorio.Obtener(clienteId);
        if(usuario == null)
        {
            return string.Empty;
        }

        return $"{usuario.Nombre} {usuario.Apellido}".Trim();
    }

    public List<Pedido> ConsultaPedidosPorEstado(
        DateTime fechaDesde,
        DateTime fechaHasta,
        string? direccion,
        EstadoPedido? estado)
    {
        var pedidos = _repositorioPedido.ObtenerTodos()
            .Where(p => p.FechaPedido >= fechaDesde && p.FechaPedido <= fechaHasta);
        if(!string.IsNullOrWhiteSpace(direccion))
        {
            pedidos = pedidos.Where(p =>
                p.Direccion != null &&
                p.Direccion.Contains(direccion, StringComparison.OrdinalIgnoreCase));
        }

        if(estado.HasValue)
        {
            pedidos = pedidos.Where(p => p.Estado == estado.Value);
        }

        return pedidos.ToList();
    }

    public void MarcarNoEntregado(Guid idPedido)
    {
        var pedido = _repositorioPedido.Obtener(idPedido);
        if(pedido == null || pedido.Estado != EstadoPedido.EnCamino)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido tiene que tener estado en camino");
        }

        pedido.Estado = EstadoPedido.NoEntregado;
        pedido.FechaPedido = DateTime.Now;
        _repositorioPedido.Modificar(pedido);
    }

    public void MarcarDemorado(Guid idPedido)
    {
        var pedido = _repositorioPedido.Obtener(idPedido);
        if(pedido == null || pedido.Estado != EstadoPedido.Pendiente)
        {
            throw new ExcepcionObjetoNoEncontrado("El pedido tiene que tener estado pendiente para marcarse como demorado");
        }

        pedido.Estado = EstadoPedido.Demorado;
        pedido.FechaUltimoCambioEstado = DateTime.Now;
        _repositorioPedido.Modificar(pedido);
    }
}
