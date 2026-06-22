using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProcessosApi.Data;
using ProcessosApi.Models;

namespace ProcessosApi.Controllers;

[ApiController]
[Route("api/responsaveis")]
public class ResponsaveisController : ControllerBase
{
    private readonly AppDbContext _db;

    public ResponsaveisController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Responsavel>>> Listar() =>
        Ok(await _db.Responsaveis.OrderBy(r => r.Nome).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Responsavel>> Obter(int id)
    {
        var responsavel = await _db.Responsaveis.FindAsync(id);
        return responsavel is null
            ? NotFound(new { error = "Responsável não encontrado" })
            : Ok(responsavel);
    }

    [HttpPost]
    public async Task<ActionResult<Responsavel>> Criar([FromBody] Responsavel responsavel)
    {
        if (string.IsNullOrWhiteSpace(responsavel.Nome))
            return BadRequest(new { error = "Campo obrigatório faltando: nome" });

        responsavel.Id = 0;
        _db.Responsaveis.Add(responsavel);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obter), new { id = responsavel.Id }, responsavel);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Responsavel>> Atualizar(int id, [FromBody] Responsavel dados)
    {
        var responsavel = await _db.Responsaveis.FindAsync(id);
        if (responsavel is null)
            return NotFound(new { error = "Responsável não encontrado" });

        responsavel.Nome = dados.Nome;
        responsavel.Cargo = dados.Cargo;
        await _db.SaveChangesAsync();
        return Ok(responsavel);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var responsavel = await _db.Responsaveis.FindAsync(id);
        if (responsavel is null)
            return NotFound(new { error = "Responsável não encontrado" });

        if (await _db.Processos.AnyAsync(p => p.ResponsavelId == id))
            return Conflict(new { error = "Não é possível excluir responsável que possui processos associados" });

        _db.Responsaveis.Remove(responsavel);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Responsável excluído com sucesso" });
    }
}
