using Backend.Data;
using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.UsuariosSeguridad.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DireccionesController : ControllerBase
{
    private readonly AppDbContext _context;

    public DireccionesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Direccion>>> GetAll(
        [FromQuery] long? usuarioId,
        CancellationToken cancellationToken)
    {
        var query = _context.Direcciones.AsNoTracking();

        if (usuarioId.HasValue)
            query = query.Where(d => d.UsuarioId == usuarioId.Value);

        var direcciones = await query.ToListAsync(cancellationToken);
        return Ok(direcciones);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Direccion>> GetById(long id, CancellationToken cancellationToken)
    {
        var direccion = await _context.Direcciones
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DireccionId == id, cancellationToken);

        if (direccion is null)
            return NotFound(new { mensaje = $"Dirección con ID {id} no encontrada." });

        return Ok(direccion);
    }

    [HttpPost]
    public async Task<ActionResult<Direccion>> Create([FromBody] Direccion input, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input.PaisIso) || input.PaisIso.Length != 2)
        {
            return BadRequest(new
            {
                mensaje = "El campo PaisIso debe contener exactamente 2 caracteres (código ISO)."
            });
        }

        if (input.UsuarioId.HasValue)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioId == input.UsuarioId.Value, cancellationToken);

            if (!usuarioExiste)
                return NotFound(new { mensaje = $"Usuario con ID {input.UsuarioId.Value} no encontrado." });
        }

        var direccion = new Direccion
        {
            UsuarioId = input.UsuarioId,
            Alias = input.Alias,
            PaisIso = input.PaisIso.ToUpperInvariant(),
            DepartamentoEstado = input.DepartamentoEstado,
            Ciudad = input.Ciudad,
            CodigoPostal = input.CodigoPostal,
            LineaDireccion1 = input.LineaDireccion1,
            LineaDireccion2 = input.LineaDireccion2,
            Referencia = input.Referencia,
            Latitud = input.Latitud,
            Longitud = input.Longitud,
            EsPrincipal = input.EsPrincipal
        };

        _context.Direcciones.Add(direccion);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = direccion.DireccionId }, direccion);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<Direccion>> Update(long id, [FromBody] Direccion input, CancellationToken cancellationToken)
    {
        var direccion = await _context.Direcciones
            .FirstOrDefaultAsync(d => d.DireccionId == id, cancellationToken);

        if (direccion is null)
            return NotFound(new { mensaje = $"Dirección con ID {id} no encontrada." });

        if (string.IsNullOrWhiteSpace(input.PaisIso) || input.PaisIso.Length != 2)
        {
            return BadRequest(new
            {
                mensaje = "El campo PaisIso debe contener exactamente 2 caracteres (código ISO)."
            });
        }

        if (input.UsuarioId.HasValue)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioId == input.UsuarioId.Value, cancellationToken);

            if (!usuarioExiste)
                return NotFound(new { mensaje = $"Usuario con ID {input.UsuarioId.Value} no encontrado." });
        }

        direccion.UsuarioId = input.UsuarioId;
        direccion.Alias = input.Alias;
        direccion.PaisIso = input.PaisIso.ToUpperInvariant();
        direccion.DepartamentoEstado = input.DepartamentoEstado;
        direccion.Ciudad = input.Ciudad;
        direccion.CodigoPostal = input.CodigoPostal;
        direccion.LineaDireccion1 = input.LineaDireccion1;
        direccion.LineaDireccion2 = input.LineaDireccion2;
        direccion.Referencia = input.Referencia;
        direccion.Latitud = input.Latitud;
        direccion.Longitud = input.Longitud;
        direccion.EsPrincipal = input.EsPrincipal;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(direccion);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var direccion = await _context.Direcciones
            .FirstOrDefaultAsync(d => d.DireccionId == id, cancellationToken);

        if (direccion is null)
            return NotFound(new { mensaje = $"Dirección con ID {id} no encontrada." });

        _context.Direcciones.Remove(direccion);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
