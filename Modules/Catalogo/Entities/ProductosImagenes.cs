namespace ProyectoBackend_PW2.Modules.Catalogo.Entities;

public class ProductosImagenes
{
    public int ImagenId { get; }
    public int ProductoId { get; set; }
    public long? VarianteId { get; set; }
    public string Url { get; set; }
    public string? TextoAlternativo { get; set; }
    public int Orden { get; set; }
    public bool EsPortada { get; set; }
    public Productos Productos { get; set; }
}