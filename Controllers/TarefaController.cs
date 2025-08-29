using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrilhaApiDesafio.Context;
using TrilhaApiDesafio.Models;

namespace TrilhaApiDesafio.Controllers;

[ApiController]
[Route("[controller]")]
public class TarefaController : ControllerBase
{
    private readonly OrganizadorContext _context;

    public TarefaController(OrganizadorContext context)
    {
        _context = context;
    }

    // GET /Tarefa/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarefa>> ObterPorId([FromRoute] int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return NotFound();
        return Ok(tarefa);
    }

    // GET /Tarefa/ObterTodos
    [HttpGet("ObterTodos")]
    public async Task<ActionResult<IEnumerable<Tarefa>>> ObterTodos()
    {
        var lista = await _context.Tarefas.AsNoTracking().ToListAsync();
        return Ok(lista);
    }

    // GET /Tarefa/ObterPorTitulo?titulo=
    [HttpGet("ObterPorTitulo")]
    public async Task<ActionResult<IEnumerable<Tarefa>>> ObterPorTitulo([FromQuery] string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            return BadRequest("Informe o título para pesquisa.");

        var lista = await _context.Tarefas.AsNoTracking()
            .Where(t => EF.Functions.Like(t.Titulo, $"%{titulo}%"))
            .ToListAsync();

        return Ok(lista);
    }

    // GET /Tarefa/ObterPorData?data=2022-06-08
    [HttpGet("ObterPorData")]
    public async Task<ActionResult<IEnumerable<Tarefa>>> ObterPorData([FromQuery] DateTime data)
    {
        var dataOnly = data.Date;
        var lista = await _context.Tarefas.AsNoTracking()
            .Where(t => t.Data.Date == dataOnly)
            .ToListAsync();

        return Ok(lista);
    }

    // GET /Tarefa/ObterPorStatus?status=Pendente
    [HttpGet("ObterPorStatus")]
    public async Task<ActionResult<IEnumerable<Tarefa>>> ObterPorStatus([FromQuery] StatusTarefa status)
    {
        var lista = await _context.Tarefas.AsNoTracking()
            .Where(t => t.Status == status)
            .ToListAsync();

        return Ok(lista);
    }

    // POST /Tarefa
    [HttpPost]
    public async Task<ActionResult<Tarefa>> Criar([FromBody] Tarefa tarefa)
    {
        if (tarefa is null) return BadRequest();
        if (string.IsNullOrWhiteSpace(tarefa.Titulo))
            return BadRequest("Título é obrigatório.");

        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterPorId), new { id = tarefa.Id }, tarefa);
    }

    // PUT /Tarefa/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Atualizar([FromRoute] int id, [FromBody] Tarefa tarefaAtualizada)
    {
        if (id != tarefaAtualizada.Id)
            return BadRequest("Id do path difere do corpo.");

        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return NotFound();

        tarefa.Titulo = tarefaAtualizada.Titulo;
        tarefa.Descricao = tarefaAtualizada.Descricao;
        tarefa.Data = tarefaAtualizada.Data;
        tarefa.Status = tarefaAtualizada.Status;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /Tarefa/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Deletar([FromRoute] int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return NotFound();

        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
