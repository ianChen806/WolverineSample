using Microsoft.AspNetCore.Mvc;
using Wolverine;
using WolverineSample.Api.Features.Todos.Commands;
using WolverineSample.Api.Features.Todos.Queries;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly IMessageBus _bus;

    public TodosController(IMessageBus bus)
    {
        _bus = bus;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoCommand command)
    {
        var todo = await _bus.InvokeAsync<TodoItem>(command);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bus.InvokeAsync<bool>(new DeleteTodoCommand(id));
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todos = await _bus.InvokeAsync<List<TodoItem>>(new GetAllTodosQuery());
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var todo = await _bus.InvokeAsync<TodoItem?>(new GetTodoByIdQuery(id));
        if (todo == null)
        {
            return NotFound();
        }

        return Ok(todo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoRequest request)
    {
        var command = new UpdateTodoCommand(id, request.Title, request.Description, request.IsCompleted);
        var todo = await _bus.InvokeAsync<TodoItem?>(command);

        if (todo == null)
        {
            return NotFound();
        }

        return Ok(todo);
    }
}

public record UpdateTodoRequest(string Title, string? Description, bool IsCompleted);