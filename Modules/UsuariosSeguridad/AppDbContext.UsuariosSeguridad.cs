using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public partial class AppDbContext
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();
    public DbSet<RolPermiso> RolesPermisos => Set<RolPermiso>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();
}
