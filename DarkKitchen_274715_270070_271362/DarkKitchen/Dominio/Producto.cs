using Dominio.Enums;
using Dominio.Excepciones;

namespace Dominio;

public class Producto
{
    public Guid Id { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public int Precio { get; set; }
    public string? LineaProducto { get; set; }
    public CategoriaProducto Categoria { get; set; }
    public IEnumerable<string>? LinksImagenes { get; set; }
    public bool EstadoActivo { get; set; }

    public void ValidarNombre()
    {
        if(Nombre == null)
        {
            throw new ExcepcionProductoInvalido("El nombre no puede ser nulo");
        }
        else if(Nombre.Trim().Length < 10)
        {
            throw new ExcepcionProductoInvalido("El nombre debe tener al menos 10 caracteres");
        }
    }

    public void ValidarCodigo()
    {
        if(Codigo.Trim().Length < 5)
        {
            throw new ExcepcionProductoInvalido("El codigo debe tener al menos 5 caracteres");
        }

        if(Codigo.Trim().Length > 20)
        {
            throw new ExcepcionProductoInvalido("El codigo debe tener maximo 20 caracteres");
        }
    }

    public void ValidarDescripcion()
    {
        if(Descripcion.Trim().Length < 20)
        {
            throw new ExcepcionProductoInvalido("La descripcion debe tener al menos 20 caracteres");
        }

        if(Descripcion.Trim().Length > 500)
        {
            throw new ExcepcionProductoInvalido("La descripcion debe tener maximo 500 caracteres");
        }
    }

    public void ValidarImagenes()
    {
        if(LinksImagenes == null || !LinksImagenes.Any())
        {
            throw new ExcepcionProductoInvalido("Debe haber al menos una foto");
        }

        if(LinksImagenes.Count() > 3)
        {
            throw new ExcepcionProductoInvalido("Debe haber maximo 3 fotos");
        }
    }
}
