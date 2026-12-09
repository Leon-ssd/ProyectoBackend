namespace ProyectoBackend_PW2.Modules.Catalogo.Entities;

public class Productos
{
    public int ProductoId { get; }
    public int TiendaId { get; set; }
    public int? MarcaId { get; set; }
    public string Nombre { get; set; }
    public string Slug { get; set; }
    public string DescripcionCorta { get; set; }
    public string? DescripcionLarga { get; set; }
    public string TipoProducto { get; set; }
    public string Estado { get; set; }
    public DateTime CreadoEn { get; set; }
    //public Tienda Tienda { get; set; }
    public Marcas? Marca { get; set; }
    public ICollection<ProductosCategorias> ProductosCategorias { get; set; }
    public ICollection<ProductosImagenes> ProductosImagenes { get; set; }
    public ICollection<ProductoVariante> Variantes { get; set; } = [];
}
