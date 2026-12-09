namespace ProyectoBackend_PW2.Modules.Catalogo.Entities;

public class ProductosCategorias
{
    public int ProductoId { get; set; }
    public int CategoriaId { get; set; }
    public bool EsPrincipal { get; set; }
    public Productos Producto { get; set; }
    public Categorias Categoria { get; set; }
}