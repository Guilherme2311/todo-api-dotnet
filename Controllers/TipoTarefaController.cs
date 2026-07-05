using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.Data;

namespace ToDoApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TipoTarefaController : ControllerBase
{
    private readonly AppDbContext _context;

    public TipoTarefaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var tipos = await _context.TiposTarefa.ToListAsync();

        return Ok(tipos);
    }
}