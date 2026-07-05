using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.Data;
using ToDoApi.DTOs;
using ToDoApi.Models;

namespace ToDoApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TarefaController : ControllerBase
{
    private readonly AppDbContext _context;

    public TarefaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tarefas = await _context.Tarefas
            .Include(t => t.TipoTarefa)
            .ToListAsync();

        var result = tarefas.Select(t => new TarefaDto
        {
            Id = t.Id,
            Titulo = t.Titulo,
            Descricao = t.Descricao,
            Concluida = t.Concluida,
            DataCriacao = t.DataCriacao,
            TipoTarefa = t.TipoTarefa.Descricao
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tarefa = await _context.Tarefas
            .Include(t => t.TipoTarefa)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tarefa == null)
            return NotFound();

        return Ok(new TarefaDto
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            Concluida = tarefa.Concluida,
            DataCriacao = tarefa.DataCriacao,
            TipoTarefa = tarefa.TipoTarefa.Descricao
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTarefaDto dto)
    {
        var tipoExiste = await _context.TiposTarefa
            .AnyAsync(t => t.Id == dto.TipoTarefaId);

        if (!tipoExiste)
            return BadRequest("Tipo de tarefa inválido.");

        var tarefa = new Tarefa
        {
            Titulo = dto.Titulo,
            Descricao = dto.Descricao,
            TipoTarefaId = dto.TipoTarefaId,
            DataCriacao = DateTime.UtcNow,
            Concluida = false
        };

        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = tarefa.Id }, tarefa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTarefaDto dto)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);

        if (tarefa == null)
            return NotFound();

        var tipoExiste = await _context.TiposTarefa
            .AnyAsync(t => t.Id == dto.TipoTarefaId);

        if (!tipoExiste)
            return BadRequest("Tipo de tarefa inválido.");

        tarefa.Titulo = dto.Titulo;
        tarefa.Descricao = dto.Descricao;
        tarefa.Concluida = dto.Concluida;
        tarefa.TipoTarefaId = dto.TipoTarefaId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);

        if (tarefa == null)
            return NotFound();

        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}