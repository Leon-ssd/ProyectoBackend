using Backend.Data;
using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.UsuariosSeguridad.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditoriasController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuditoriasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Auditoria>>> GetAll(
        [FromQuery] string? tabla,
        [FromQuery] long? usuarioId,
        [FromQuery] string? accion,
        CancellationToken cancellationToken)
    {
        var query = _context.Auditorias.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tabla))
            query = query.Where(a => a.TablaAfectada == tabla);

        if (usuarioId.HasValue)
            query = query.Where(a => a.UsuarioId == usuarioId.Value);

        if (!string.IsNullOrWhiteSpace(accion))
            query = query.Where(a => a.Accion == accion);

        var auditorias = await query
            .OrderByDescending(a => a.FechaEvento)
            .ToListAsync(cancellationToken);

        return Ok(auditorias);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<Auditoria>> GetById(long id, CancellationToken cancellationToken)
    {
        var auditoria = await _context.Auditorias
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AuditoriaId == id, cancellationToken);

        if (auditoria is null)
            return NotFound(new { mensaje = $"Registro de auditoría con ID {id} no encontrado." });

        return Ok(auditoria);
    }

    [HttpPost]
    public async Task<ActionResult<Auditoria>> Create([FromBody] Auditoria input, CancellationToken cancellationToken)
    {
        if (input.UsuarioId.HasValue)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioId == input.UsuarioId.Value, cancellationToken);

            if (!usuarioExiste)
                return NotFound(new { mensaje = $"Usuario con ID {input.UsuarioId.Value} no encontrado." });
        }

        var ipOrigen = input.IpOrigen ?? HttpContext.Connection.RemoteIpAddress?.ToString();

        var headerUserAgent = Request.Headers.UserAgent.ToString();
        var userAgent = input.UserAgent ?? (string.IsNullOrWhiteSpace(headerUserAgent) ? null : headerUserAgent);
        if (userAgent is not null && userAgent.Length > 255)
            userAgent = userAgent[..255];

        var auditoria = new Auditoria
        {
            UsuarioId = input.UsuarioId,
            TablaAfectada = input.TablaAfectada,
            RegistroId = input.RegistroId,
            Accion = input.Accion,
            DatosAnteriores = input.DatosAnteriores,
            DatosNuevos = input.DatosNuevos,
            IpOrigen = ipOrigen,
            UserAgent = userAgent,
            FechaEvento = DateTime.UtcNow
        };

        _context.Auditorias.Add(auditoria);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = auditoria.AuditoriaId }, auditoria);
    }
}
