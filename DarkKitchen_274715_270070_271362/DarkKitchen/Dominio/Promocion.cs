using Dominio.Excepciones;

namespace Dominio;

public class Promocion
{
    public Guid Id { get; set; }
    public string? Nombre { get; set; }
    public DateTime FechaDesde { get; set; }
    public DateTime FechaHasta { get; set; }
    public int PorcentajeDescuento { get; set; }
    public ICollection<Producto> Productos { get; set; } = [];

    public void ValidarNombre()
    {
        if(Nombre == null || Nombre.Trim().Length == 0)
        {
            throw new ExcepcionPromocionInvalida("El nombre no puede ser nulo ni vacío");
        }
    }

    public void ValidarFechas()
    {
        if(FechaHasta <= FechaDesde)
        {
            throw new ExcepcionPromocionInvalida("La fecha hasta debe ser posterior a la fecha desde");
        }
    }

    public void ValidarPorcentaje()
    {
        if(PorcentajeDescuento <= 0)
        {
            throw new ExcepcionPromocionInvalida("El porcentaje de descuento debe ser mayor a 0");
        }

        if(PorcentajeDescuento > 100)
        {
            throw new ExcepcionPromocionInvalida("El porcentaje de descuento no puede ser mayor a 100");
        }
    }

    public bool EstaVigente(DateTime fecha)
    {
        return fecha >= FechaDesde && fecha <= FechaHasta;
    }
}
