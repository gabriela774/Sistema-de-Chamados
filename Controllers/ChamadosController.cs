// Controllers/ChamadosController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaChamados.Data;
using SistemaChamados.Models;

namespace SistemaChamados.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly AppDbContext _db;

    public ChamadosController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/chamados
    [HttpGet]
    public async Task<ActionResult<List<Chamado>>> Listar()
    {
        return Ok(await _db.Chamados.ToListAsync());
    }

    // GET /api/chamados/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Chamado>> BuscarPorId(int id)
    {
        var chamado = await _db.Chamados.FindAsync(id);

        if (chamado == null)
            return NotFound($"Chamado {id} não encontrado.");

        return Ok(chamado);
    }

    // POST /api/chamados
    [HttpPost]
    public async Task<ActionResult<Chamado>> Criar([FromBody] Chamado novoChamado)
    {
        novoChamado.CriadoEm = DateTime.Now;
        novoChamado.Status = Status.Aberto;

        _db.Chamados.Add(novoChamado);
        await _db.SaveChangesAsync(); // salva no banco de verdade

        return CreatedAtAction(nameof(BuscarPorId), new { id = novoChamado.Id }, novoChamado);
    }

    // PUT /api/chamados/1/status
    [HttpPut("{id}/status")]
    public async Task<ActionResult> AtualizarStatus(int id, [FromBody] Status novoStatus)
    {
        var chamado = await _db.Chamados.FindAsync(id);

        if (chamado == null)
            return NotFound($"Chamado {id} não encontrado.");

        chamado.Status = novoStatus;

        if (novoStatus == Status.Fechado)
            chamado.FechadoEm = DateTime.Now;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /api/chamados/1
    [HttpDelete("{id}")]
    public async Task<ActionResult> Deletar(int id)
    {
        var chamado = await _db.Chamados.FindAsync(id);

        if (chamado == null)
            return NotFound($"Chamado {id} não encontrado.");

        _db.Chamados.Remove(chamado);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}