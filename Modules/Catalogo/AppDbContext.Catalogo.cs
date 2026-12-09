using Microsoft.EntityFrameworkCore;
using ProyectoBackend_PW2.Modules.Catalogo.Entities;

namespace Backend.Data;

public partial class AppDbContext
{
    public DbSet<Atributo> Atributos => Set<Atributo>();
    public DbSet<ProductoVariante> ProductosVariantes => Set<ProductoVariante>();
    public DbSet<VariantesAtributo> VariantesAtributos => Set<VariantesAtributo>();
}
