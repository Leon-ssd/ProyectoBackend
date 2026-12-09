using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Modules.EmpresasTiendas.Entities;
using Backend.Modules.EmpresasTiendas.DTOs.DocumentosEmpresas;

namespace Backend.Modules.EmpresasTiendas.Controllers;

[ApiController]
[Route("api/empresas/{empresaId:long}/documentos")]
public class DocumentosEmpresasController : ControllerBase
{
    private readonly AppDbContext _context;

    public DocumentosEmpresasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentoEmpresaResponseDto>>> GetAll(long empresaId)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var documentos = await _context.DocumentosEmpresas
            .Where(d => d.EmpresaId == empresaId)
            .Select(d => ToDto(d))
            .ToListAsync();

        return Ok(documentos);
    }

    [HttpPost]
    public async Task<ActionResult<DocumentoEmpresaResponseDto>> Upload(long empresaId, DocumentoEmpresaCreateDto dto)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var documento = new DocumentoEmpresa
        {
            EmpresaId = empresaId,
            TipoDocumento = dto.TipoDocumento,
            UrlArchivo = dto.UrlArchivo
            // EstadoRevision queda en 'PENDIENTE' por defecto
        };

        _context.DocumentosEmpresas.Add(documento);
        await _context.SaveChangesAsync();

        return Ok(ToDto(documento));
    }

    // Flujo de revisión (lo usará el panel de admin general)
    [HttpPatch("{documentoId:long}/revision")]
    public async Task<IActionResult> Revisar(long empresaId, long documentoId, DocumentoEmpresaRevisionDto dto)
    {
        var documento = await _context.DocumentosEmpresas
            .FirstOrDefaultAsync(d => d.DocumentoId == documentoId && d.EmpresaId == empresaId);

        if (documento is null) return NotFound();

        documento.EstadoRevision = dto.EstadoRevision;
        documento.Observaciones = dto.Observaciones;
        documento.RevisadoPor = dto.RevisadoPor;

        await _context.SaveChangesAsync();

        return Ok(ToDto(documento));
    }

    private static DocumentoEmpresaResponseDto ToDto(DocumentoEmpresa d) => new()
    {
        DocumentoId = d.DocumentoId,
        EmpresaId = d.EmpresaId,
        TipoDocumento = d.TipoDocumento,
        UrlArchivo = d.UrlArchivo,
        EstadoRevision = d.EstadoRevision,
        Observaciones = d.Observaciones,
        RevisadoPor = d.RevisadoPor,
        SubidoEn = d.SubidoEn
    };
}