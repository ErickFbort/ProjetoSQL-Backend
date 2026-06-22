using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProcessosApi.Data;
using ProcessosApi.Models;

namespace ProcessosApi.Controllers;

[ApiController]
[Route("api/empresas")]
public class EmpresasController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmpresasController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Empresa>>> Listar() =>
        Ok(await _db.Empresas.OrderBy(e => e.Nome).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Empresa>> Obter(int id)
    {
        var empresa = await _db.Empresas.FindAsync(id);
        return empresa is null
            ? NotFound(new { error = "Empresa não encontrada" })
            : Ok(empresa);
    }

    [HttpPost]
    public async Task<ActionResult<Empresa>> Criar([FromBody] Empresa empresa)
    {
        if (string.IsNullOrWhiteSpace(empresa.Nome))
            return BadRequest(new { error = "Campo obrigatório faltando: nome" });

        empresa.Id = 0;
        _db.Empresas.Add(empresa);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Obter), new { id = empresa.Id }, empresa);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Empresa>> Atualizar(int id, [FromBody] Empresa dados)
    {
        var empresa = await _db.Empresas.FindAsync(id);
        if (empresa is null)
            return NotFound(new { error = "Empresa não encontrada" });

        empresa.Nome = dados.Nome;
        empresa.Cnpj = dados.Cnpj;
        await _db.SaveChangesAsync();
        return Ok(empresa);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var empresa = await _db.Empresas.FindAsync(id);
        if (empresa is null)
            return NotFound(new { error = "Empresa não encontrada" });

        if (await _db.Processos.AnyAsync(p => p.EmpresaId == id))
            return Conflict(new { error = "Não é possível excluir empresa que possui processos associados" });

        _db.Empresas.Remove(empresa);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Empresa excluída com sucesso" });
    }
}
