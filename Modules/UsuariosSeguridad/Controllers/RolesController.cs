using Backend.Data;
using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.UsuariosSeguridad.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private static readonly HashSet<string> AmbitosPermitidos = ["PLATAFORMA", "EMPRESA"];
    private readonly AppDbContext _context;

    public RolesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rol>>> GetAll(CancellationToken cancellationToken)
    {
        var roles = await _context.Roles
            .AsNoTracking()
            .Include(r => r.RolesPermisos)
                .ThenInclude(rp => rp.Permiso)
            .ToListAsync(cancellationToken);

        return Ok(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Rol>> GetById(int id, CancellationToken cancellationToken)
    {
        var rol = await _context.Roles
            .AsNoTracking()
            .Include(r => r.RolesPermisos)
                .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(r => r.RolId == id, cancellationToken);

        if (rol is null)
            return NotFound(new { mensaje = $"Rol con ID {id} no encontrado." });

        return Ok(rol);
    }

    [HttpPost]
    public async Task<ActionResult<Rol>> Create([FromBody] Rol input, CancellationToken cancellationToken)
    {
        if (!AmbitosPermitidos.Contains(input.Ambito))
        {
            return BadRequest(new
            {
                mensaje = "Ámbito inválido. Valores permitidos: PLATAFORMA, EMPRESA."
            });
        }

        var nombreExiste = await _context.Roles
            .AnyAsync(r => r.Nombre == input.Nombre, cancellationToken);

        if (nombreExiste)
            return Conflict(new { mensaje = $"Ya existe un rol con el nombre '{input.Nombre}'." });

        var rol = new Rol
        {
            Nombre = input.Nombre,
            Ambito = input.Ambito,
            Descripcion = input.Descripcion
        };

        _context.Roles.Add(rol);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = rol.RolId }, rol);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Rol>> Update(int id, [FromBody] Rol input, CancellationToken cancellationToken)
    {
        var rol = await _context.Roles
            .FirstOrDefaultAsync(r => r.RolId == id, cancellationToken);

        if (rol is null)
            return NotFound(new { mensaje = $"Rol con ID {id} no encontrado." });

        if (!AmbitosPermitidos.Contains(input.Ambito))
        {
            return BadRequest(new
            {
                mensaje = "Ámbito inválido. Valores permitidos: PLATAFORMA, EMPRESA."
            });
        }

        var nombreDuplicado = await _context.Roles
            .AnyAsync(r => r.Nombre == input.Nombre && r.RolId != id, cancellationToken);

        if (nombreDuplicado)
            return Conflict(new { mensaje = $"El nombre '{input.Nombre}' ya está en uso por otro rol." });

        rol.Nombre = input.Nombre;
        rol.Ambito = input.Ambito;
        rol.Descripcion = input.Descripcion;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(rol);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var rol = await _context.Roles
            .FirstOrDefaultAsync(r => r.RolId == id, cancellationToken);

        if (rol is null)
            return NotFound(new { mensaje = $"Rol con ID {id} no encontrado." });

        var enUso = await _context.UsuariosRoles
            .AnyAsync(ur => ur.RolId == id, cancellationToken);

        if (enUso)
        {
            return Conflict(new
            {
                mensaje = $"No se puede eliminar el rol {id} porque está asignado a uno o más usuarios."
            });
        }

        _context.Roles.Remove(rol);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                mensaje = $"No se puede eliminar el rol {id} por restricción de llave foránea en usuarios_roles."
            });
        }

        return NoContent();
    }

    [HttpGet("{id:int}/permisos")]
    public async Task<ActionResult<IEnumerable<Permiso>>> GetPermisos(int id, CancellationToken cancellationToken)
    {
        var rolExiste = await _context.Roles
            .AnyAsync(r => r.RolId == id, cancellationToken);

        if (!rolExiste)
            return NotFound(new { mensaje = $"Rol con ID {id} no encontrado." });

        var permisos = await _context.RolesPermisos
            .AsNoTracking()
            .Where(rp => rp.RolId == id)
            .Select(rp => rp.Permiso)
            .ToListAsync(cancellationToken);

        return Ok(permisos);
    }

    [HttpPost("{id:int}/permisos/{permisoId:int}")]
    public async Task<ActionResult<RolPermiso>> AssignPermiso(int id, int permisoId, CancellationToken cancellationToken)
    {
        var rolExiste = await _context.Roles
            .AnyAsync(r => r.RolId == id, cancellationToken);

        if (!rolExiste)
            return NotFound(new { mensaje = $"Rol con ID {id} no encontrado." });

        var permisoExiste = await _context.Permisos
            .AnyAsync(p => p.PermisoId == permisoId, cancellationToken);

        if (!permisoExiste)
            return NotFound(new { mensaje = $"Permiso con ID {permisoId} no encontrado." });

        var yaAsignado = await _context.RolesPermisos
            .AnyAsync(rp => rp.RolId == id && rp.PermisoId == permisoId, cancellationToken);

        if (yaAsignado)
            return Conflict(new { mensaje = $"El permiso {permisoId} ya está asignado al rol {id}." });

        var rolPermiso = new RolPermiso
        {
            RolId = id,
            PermisoId = permisoId
        };

        _context.RolesPermisos.Add(rolPermiso);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetPermisos), new { id }, rolPermiso);
    }

    [HttpDelete("{id:int}/permisos/{permisoId:int}")]
    public async Task<IActionResult> RemovePermiso(int id, int permisoId, CancellationToken cancellationToken)
    {
        var rolPermiso = await _context.RolesPermisos
            .FirstOrDefaultAsync(rp => rp.RolId == id && rp.PermisoId == permisoId, cancellationToken);

        if (rolPermiso is null)
            return NotFound(new { mensaje = $"La relación entre el rol {id} y el permiso {permisoId} no existe." });

        _context.RolesPermisos.Remove(rolPermiso);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
