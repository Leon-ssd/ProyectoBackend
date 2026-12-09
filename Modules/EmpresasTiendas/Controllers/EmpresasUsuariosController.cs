using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Modules.EmpresasTiendas.Entities;
using Backend.Modules.EmpresasTiendas.DTOs.EmpresasUsuarios;

namespace Backend.Modules.EmpresasTiendas.Controllers;

[ApiController]
[Route("api/empresas/{empresaId:long}/usuarios")]
public class EmpresasUsuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmpresasUsuariosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmpresaUsuarioResponseDto>>> GetAll(long empresaId)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var miembros = await _context.EmpresasUsuarios
            .Where(eu => eu.EmpresaId == empresaId)
            .Select(eu => ToDto(eu))
            .ToListAsync();

        return Ok(miembros);
    }

    [HttpPost]
    public async Task<ActionResult<EmpresaUsuarioResponseDto>> Add(long empresaId, EmpresaUsuarioCreateDto dto)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var yaMiembro = await _context.EmpresasUsuarios
            .AnyAsync(eu => eu.EmpresaId == empresaId && eu.UsuarioId == dto.UsuarioId);

        if (yaMiembro)
            return Conflict("Este usuario ya pertenece a esta empresa.");

        var empresaUsuario = new EmpresaUsuario
        {
            EmpresaId = empresaId,
            UsuarioId = dto.UsuarioId,
            RolId = dto.RolId
        };

        _context.EmpresasUsuarios.Add(empresaUsuario);
        await _context.SaveChangesAsync();

        return Ok(ToDto(empresaUsuario));
    }

    [HttpPatch("{empresaUsuarioId:long}/desactivar")]
    public async Task<IActionResult> Desactivar(long empresaId, long empresaUsuarioId)
    {
        var relacion = await _context.EmpresasUsuarios
            .FirstOrDefaultAsync(eu => eu.EmpresaUsuarioId == empresaUsuarioId && eu.EmpresaId == empresaId);

        if (relacion is null) return NotFound();

        relacion.Activo = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static EmpresaUsuarioResponseDto ToDto(EmpresaUsuario eu) => new()
    {
        EmpresaUsuarioId = eu.EmpresaUsuarioId,
        EmpresaId = eu.EmpresaId,
        UsuarioId = eu.UsuarioId,
        RolId = eu.RolId,
        Activo = eu.Activo,
        CreadoEn = eu.CreadoEn
    };
}