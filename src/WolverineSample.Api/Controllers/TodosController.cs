using MediatR;
using Microsoft.AspNetCore.Mvc;
using WolverineSample.Api.Features.Todos.Commands;
using WolverineSample.Api.Features.Todos.Queries;

namespace WolverineSample.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly IMediator _mediator;

    public TodosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todos = await _mediator.Send(new GetAllTodosQuery());
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var todo = await _mediator.Send(new GetTodoByIdQuery(id));
        if (todo == null)
            return NotFound();

        return Ok(todo);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoCommand command)
    {
        var todo = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoRequest request)
    {
        var command = new UpdateTodoCommand(id, request.Title, request.Description, request.IsCompleted);
        var todo = await _mediator.Send(command);

        if (todo == null)
            return NotFound();

        return Ok(todo);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteTodoCommand(id));
        if (!result)
            return NotFound();

        return NoContent();
    }
}

public record UpdateTodoRequest(string Title, string? Description, bool IsCompleted);