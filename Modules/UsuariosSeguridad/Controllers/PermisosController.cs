using Backend.Data;
using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.UsuariosSeguridad.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PermisosController : ControllerBase
{
    private readonly AppDbContext _context;

    public PermisosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Permiso>>> GetAll(
        [FromQuery] string? modulo,
        CancellationToken cancellationToken)
    {
        var query = _context.Permisos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(modulo))
            query = query.Where(p => p.Modulo == modulo);

        var permisos = await query.ToListAsync(cancellationToken);
        return Ok(permisos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Permiso>> GetById(int id, CancellationToken cancellationToken)
    {
        var permiso = await _context.Permisos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PermisoId == id, cancellationToken);

        if (permiso is null)
            return NotFound(new { mensaje = $"Permiso con ID {id} no encontrado." });

        return Ok(permiso);
    }

    [HttpPost]
    public async Task<ActionResult<Permiso>> Create([FromBody] Permiso input, CancellationToken cancellationToken)
    {
        var codigoExiste = await _context.Permisos
            .AnyAsync(p => p.Codigo == input.Codigo, cancellationToken);

        if (codigoExiste)
            return Conflict(new { mensaje = $"Ya existe un permiso con el código '{input.Codigo}'." });

        var permiso = new Permiso
        {
            Codigo = input.Codigo,
            Modulo = input.Modulo,
            Descripcion = input.Descripcion
        };

        _context.Permisos.Add(permiso);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = permiso.PermisoId }, permiso);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Permiso>> Update(int id, [FromBody] Permiso input, CancellationToken cancellationToken)
    {
        var permiso = await _context.Permisos
            .FirstOrDefaultAsync(p => p.PermisoId == id, cancellationToken);

        if (permiso is null)
            return NotFound(new { mensaje = $"Permiso con ID {id} no encontrado." });

        var codigoDuplicado = await _context.Permisos
            .AnyAsync(p => p.Codigo == input.Codigo && p.PermisoId != id, cancellationToken);

        if (codigoDuplicado)
            return Conflict(new { mensaje = $"El código '{input.Codigo}' ya está en uso por otro permiso." });

        permiso.Codigo = input.Codigo;
        permiso.Modulo = input.Modulo;
        permiso.Descripcion = input.Descripcion;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(permiso);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var permiso = await _context.Permisos
            .FirstOrDefaultAsync(p => p.PermisoId == id, cancellationToken);

        if (permiso is null)
            return NotFound(new { mensaje = $"Permiso con ID {id} no encontrado." });

        _context.Permisos.Remove(permiso);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
