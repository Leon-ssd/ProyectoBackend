namespace ProyectoBackend_PW2.Modules.Catalogo.Entities;

public class Marcas
{
    public int MarcaId { get; }
    public string Nombre { get; set; }
    public string Slug { get; set; }
    public string LogoUrl { get; set; }
    public bool Activa { get; set; }
    public ICollection<Productos> Productos { get; set; }
}