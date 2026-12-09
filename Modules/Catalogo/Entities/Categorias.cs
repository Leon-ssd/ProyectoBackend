namespace ProyectoBackend_PW2.Modules.Catalogo.Entities;

public class Categorias
{
    public int CategoriaId { get; }
    public int? CategoriaPadreId { get; set; }
    public string Nombre { get; set; }
    public string Slug { get; set; }
    public int Nivel { get; set; }
    public bool Activa { get; set; }
    public Categorias CategoriaPadre { get; set; }
    public ICollection<Categorias> Subcategorias { get; set; } = new List<Categorias>();
    public ICollection<ProductosCategorias> ProductosCategorias { get; set; }
}