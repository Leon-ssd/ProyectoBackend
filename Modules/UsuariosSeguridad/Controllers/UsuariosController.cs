using Backend.Data;
using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.UsuariosSeguridad.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private static readonly HashSet<string> EstadosPermitidos = ["ACTIVO", "INACTIVO", "SUSPENDIDO"];
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetAll(CancellationToken cancellationToken)
    {
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuariosRoles)
                .ThenInclude(ur => ur.Rol)
            .ToListAsync(cancellationToken);

        return Ok(usuarios);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Usuario>> GetById(long id, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuariosRoles)
                .ThenInclude(ur => ur.Rol)
            .Include(u => u.Direcciones)
            .FirstOrDefaultAsync(u => u.UsuarioId == id, cancellationToken);

        if (usuario is null)
            return NotFound(new { mensaje = $"Usuario con ID {id} no encontrado." });

        return Ok(usuario);
    }

    [HttpPost]
    public async Task<ActionResult<Usuario>> Create([FromBody] Usuario input, CancellationToken cancellationToken)
    {
        if (!EstadosPermitidos.Contains(input.Estado))
        {
            return BadRequest(new
            {
                mensaje = "Estado inválido. Valores permitidos: ACTIVO, INACTIVO, SUSPENDIDO."
            });
        }

        var emailExiste = await _context.Usuarios
            .AnyAsync(u => u.Email == input.Email, cancellationToken);

        if (emailExiste)
            return Conflict(new { mensaje = $"Ya existe un usuario con el email '{input.Email}'." });

        var ahora = DateTime.UtcNow;
        var usuario = new Usuario
        {
            Email = input.Email,
            PasswordHash = input.PasswordHash,
            Nombres = input.Nombres,
            Apellidos = input.Apellidos,
            Telefono = input.Telefono,
            Estado = input.Estado,
            EmailVerificado = input.EmailVerificado,
            UltimoAcceso = input.UltimoAcceso,
            CreadoEn = ahora,
            ActualizadoEn = ahora
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = usuario.UsuarioId }, usuario);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<Usuario>> Update(long id, [FromBody] Usuario input, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == id, cancellationToken);

        if (usuario is null)
            return NotFound(new { mensaje = $"Usuario con ID {id} no encontrado." });

        if (!EstadosPermitidos.Contains(input.Estado))
        {
            return BadRequest(new
            {
                mensaje = "Estado inválido. Valores permitidos: ACTIVO, INACTIVO, SUSPENDIDO."
            });
        }

        var emailDuplicado = await _context.Usuarios
            .AnyAsync(u => u.Email == input.Email && u.UsuarioId != id, cancellationToken);

        if (emailDuplicado)
            return Conflict(new { mensaje = $"El email '{input.Email}' ya está en uso por otro usuario." });

        usuario.Email = input.Email;
        usuario.PasswordHash = input.PasswordHash;
        usuario.Nombres = input.Nombres;
        usuario.Apellidos = input.Apellidos;
        usuario.Telefono = input.Telefono;
        usuario.Estado = input.Estado;
        usuario.EmailVerificado = input.EmailVerificado;
        usuario.UltimoAcceso = input.UltimoAcceso;
        usuario.ActualizadoEn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(usuario);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == id, cancellationToken);

        if (usuario is null)
            return NotFound(new { mensaje = $"Usuario con ID {id} no encontrado." });

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpGet("{id:long}/roles")]
    public async Task<ActionResult<IEnumerable<Rol>>> GetRoles(long id, CancellationToken cancellationToken)
    {
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.UsuarioId == id, cancellationToken);

        if (!usuarioExiste)
            return NotFound(new { mensaje = $"Usuario con ID {id} no encontrado." });

        var roles = await _context.UsuariosRoles
            .AsNoTracking()
            .Where(ur => ur.UsuarioId == id)
            .Select(ur => ur.Rol)
            .ToListAsync(cancellationToken);

        return Ok(roles);
    }

    [HttpPost("{id:long}/roles/{rolId:int}")]
    public async Task<ActionResult<UsuarioRol>> AssignRol(long id, int rolId, CancellationToken cancellationToken)
    {
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u => u.UsuarioId == id, cancellationToken);

        if (!usuarioExiste)
            return NotFound(new { mensaje = $"Usuario con ID {id} no encontrado." });

        var rolExiste = await _context.Roles
            .AnyAsync(r => r.RolId == rolId, cancellationToken);

        if (!rolExiste)
            return NotFound(new { mensaje = $"Rol con ID {rolId} no encontrado." });

        var yaAsignado = await _context.UsuariosRoles
            .AnyAsync(ur => ur.UsuarioId == id && ur.RolId == rolId, cancellationToken);

        if (yaAsignado)
            return Conflict(new { mensaje = $"El rol {rolId} ya está asignado al usuario {id}." });

        var usuarioRol = new UsuarioRol
        {
            UsuarioId = id,
            RolId = rolId,
            AsignadoEn = DateTime.UtcNow
        };

        _context.UsuariosRoles.Add(usuarioRol);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetRoles), new { id }, usuarioRol);
    }

    [HttpDelete("{id:long}/roles/{rolId:int}")]
    public async Task<IActionResult> RemoveRol(long id, int rolId, CancellationToken cancellationToken)
    {
        var usuarioRol = await _context.UsuariosRoles
            .FirstOrDefaultAsync(ur => ur.UsuarioId == id && ur.RolId == rolId, cancellationToken);

        if (usuarioRol is null)
            return NotFound(new { mensaje = $"La relación entre el usuario {id} y el rol {rolId} no existe." });

        _context.UsuariosRoles.Remove(usuarioRol);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
