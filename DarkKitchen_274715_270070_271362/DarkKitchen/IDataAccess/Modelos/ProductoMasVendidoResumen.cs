namespace IDataAccess.Modelos;

public class ProductoMasVendidoResumen
{
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public int Cantidad { get; set; }
    public IEnumerable<string>? LinksImagenes { get; set; }
}
