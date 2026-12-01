using Dominio;
using Dominio.Enums;
using Dominio.Excepciones;
using ILogicaNegocio;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Controllers.Productos.Modelos.Entrada;
using WebAPI.Controllers.Productos.Modelos.Salida;
using WebAPI.Filters;

namespace WebAPI.Controllers.Productos;

[ApiController]
[Route("api/productos")]
public class ProductosController(IProductoServicio servicio, IPedidoServicio pedidoServicio, IImportadorManager importadorManager) : ControllerBase
{
    private readonly IProductoServicio _servicio = servicio;
    private readonly IPedidoServicio _pedidoServicio = pedidoServicio;
    private readonly IImportadorManager _importadorManager = importadorManager;

    [HttpPost]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Agregar([FromBody] ProductoRequest request)
    {
        try
        {
            var usuario = (Usuario)HttpContext.Items["usuario"]!;
            var creado = _servicio.Agregar(request.ToEntity(), usuario.Email!);
            return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, new ProductoResponse(creado));
        }
        catch(ExcepcionProductoInvalido ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Obtener(Guid id)
    {
        try
        {
            var producto = _servicio.Obtener(id);
            return Ok(new ProductoResponse(producto));
        }
        catch(ExcepcionProductoNoEncontrado ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    [AutorizationFilter(RolUsuario.Cliente, RolUsuario.Administrativo)]
    public IActionResult ObtenerProductos([FromQuery] string? lineaProducto,
        [FromQuery] CategoriaProducto? categoria,
        [FromQuery] string? nombre,
        [FromQuery] bool? activo)
    {
        var productos = _servicio.ObtenerPorFiltros(lineaProducto, categoria, nombre);
        if(activo.HasValue)
        {
            productos = productos.Where(p => p.EstadoActivo == activo.Value);
        }

        return Ok(productos.Select(p => new ProductoResponse(p)));
    }

    [HttpGet("mas-vendidos")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult ObtenerMasVendidos([FromQuery] DateTime fechaDesde, [FromQuery] DateTime fechaHasta)
    {
        var productos = _pedidoServicio.ObtenerTop5ProductosMasVendidos(fechaDesde, fechaHasta);
        return Ok(productos.Select(p => new ProductoMasVendidoResponse
        {
            Codigo = p.Codigo,
            Nombre = p.Nombre,
            Cantidad = p.Cantidad,
            LinksImagenes = p.LinksImagenes
        }));
    }

    [HttpPut("{id}")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Modificar(Guid id, [FromBody] ProductoRequest request)
    {
        try
        {
            var usuario = (Usuario)HttpContext.Items["usuario"]!;
            var producto = request.ToEntity();
            producto.Id = id;
            _servicio.Modificar(producto, usuario.Email!);
            return Ok();
        }
        catch(ExcepcionProductoNoEncontrado ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch(ExcepcionProductoInvalido ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("importadores")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult ObtenerImportadores()
    {
        var importadores = _importadorManager.ObtenerImportadoresDisponibles();
        return Ok(importadores);
    }

    [HttpPost("importacion")]
    [AutorizationFilter(RolUsuario.Administrativo)]
    public IActionResult Importar([FromForm] string nombreImportador, IFormFile archivo)
    {
        if(archivo == null || archivo.Length == 0)
        {
            return BadRequest(new { mensaje = "Se requiere un archivo válido." });
        }

        var usuario = (Usuario)HttpContext.Items["usuario"]!;
        using var stream = archivo.OpenReadStream();
        var importados = _servicio.ImportarProductos(nombreImportador, stream, usuario.Email!);
        return Ok(importados.Select(p => new ProductoResponse(p)));
    }
}
