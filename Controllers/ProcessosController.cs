using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProcessosApi.Data;
using ProcessosApi.Dtos;
using ProcessosApi.Models;

namespace ProcessosApi.Controllers;

[ApiController]
[Route("api/processos")]
public class ProcessosController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProcessosController(AppDbContext db) => _db = db;

    // GET /api/processos?search=termo
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProcessoResponseDto>>> Listar([FromQuery] string? search)
    {
        var query = _db.Processos
            .Include(p => p.Empresa)
            .Include(p => p.Responsavel)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var termo = search.Trim();
            query = query.Where(p =>
                p.NumeroProcesso.Contains(termo) ||
                p.TipoProcesso.Contains(termo) ||
                (p.Empresa != null && p.Empresa.Nome.Contains(termo)) ||
                (p.Responsavel != null && p.Responsavel.Nome.Contains(termo)) ||
                p.Status.Contains(termo) ||
                (p.Observacoes != null && p.Observacoes.Contains(termo)));
        }

        var lista = await query
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();

        return Ok(lista.Select(ToDto));
    }

    // GET /api/processos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProcessoResponseDto>> Obter(int id)
    {
        var processo = await _db.Processos
            .Include(p => p.Empresa)
            .Include(p => p.Responsavel)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (processo is null)
            return NotFound(new { error = "Processo não encontrado" });

        return Ok(ToDto(processo));
    }

    // POST /api/processos
    [HttpPost]
    public async Task<ActionResult<ProcessoResponseDto>> Criar([FromBody] ProcessoInputDto input)
    {
        var erro = Validar(input);
        if (erro is not null)
            return BadRequest(new { error = erro });

        if (await _db.Processos.AnyAsync(p => p.NumeroProcesso == input.NumeroProcesso))
            return Conflict(new { error = "Número de processo já existe" });

        var processo = new ProcessoAereo
        {
            NumeroProcesso = input.NumeroProcesso,
            TipoProcesso = input.TipoProcesso,
            EmpresaId = input.EmpresaId,
            ResponsavelId = input.ResponsavelId,
            DataInicio = input.DataInicio,
            DataPrevista = input.DataPrevista,
            Status = input.Status,
            Observacoes = input.Observacoes,
            DataCriacao = DateTime.Now,
            DataAtualizacao = DateTime.Now
        };

        _db.Processos.Add(processo);
        await _db.SaveChangesAsync();

        await CarregarRelacionados(processo);
        return CreatedAtAction(nameof(Obter), new { id = processo.Id }, ToDto(processo));
    }

    // PUT /api/processos/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProcessoResponseDto>> Atualizar(int id, [FromBody] ProcessoInputDto input)
    {
        var processo = await _db.Processos.FirstOrDefaultAsync(p => p.Id == id);
        if (processo is null)
            return NotFound(new { error = "Processo não encontrado" });

        var erro = Validar(input);
        if (erro is not null)
            return BadRequest(new { error = erro });

        processo.NumeroProcesso = input.NumeroProcesso;
        processo.TipoProcesso = input.TipoProcesso;
        processo.EmpresaId = input.EmpresaId;
        processo.ResponsavelId = input.ResponsavelId;
        processo.DataInicio = input.DataInicio;
        processo.DataPrevista = input.DataPrevista;
        processo.Status = input.Status;
        processo.Observacoes = input.Observacoes;
        processo.DataAtualizacao = DateTime.Now;

        await _db.SaveChangesAsync();

        await CarregarRelacionados(processo);
        return Ok(ToDto(processo));
    }

    // DELETE /api/processos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var processo = await _db.Processos.FirstOrDefaultAsync(p => p.Id == id);
        if (processo is null)
            return NotFound(new { error = "Processo não encontrado" });

        _db.Processos.Remove(processo);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Processo excluído com sucesso" });
    }

    // ---- helpers ----
    private static string? Validar(ProcessoInputDto i)
    {
        if (string.IsNullOrWhiteSpace(i.NumeroProcesso)) return "Campo obrigatório faltando: numero_processo";
        if (string.IsNullOrWhiteSpace(i.TipoProcesso)) return "Campo obrigatório faltando: tipo_processo";
        if (i.EmpresaId <= 0) return "Campo obrigatório faltando: empresa_id";
        if (i.ResponsavelId <= 0) return "Campo obrigatório faltando: responsavel_id";
        if (i.DataInicio == default) return "Campo obrigatório faltando: data_inicio";
        if (string.IsNullOrWhiteSpace(i.Status)) return "Campo obrigatório faltando: status";
        return null;
    }

    private async Task CarregarRelacionados(ProcessoAereo processo)
    {
        await _db.Entry(processo).Reference(p => p.Empresa).LoadAsync();
        await _db.Entry(processo).Reference(p => p.Responsavel).LoadAsync();
    }

    private static ProcessoResponseDto ToDto(ProcessoAereo p) => new()
    {
        Id = p.Id,
        NumeroProcesso = p.NumeroProcesso,
        TipoProcesso = p.TipoProcesso,
        EmpresaId = p.EmpresaId,
        ResponsavelId = p.ResponsavelId,
        DataInicio = p.DataInicio,
        DataPrevista = p.DataPrevista,
        Status = p.Status,
        Observacoes = p.Observacoes,
        DataCriacao = p.DataCriacao,
        DataAtualizacao = p.DataAtualizacao,
        EmpresaNome = p.Empresa?.Nome,
        EmpresaCnpj = p.Empresa?.Cnpj,
        ResponsavelNome = p.Responsavel?.Nome,
        ResponsavelCargo = p.Responsavel?.Cargo
    };
}
