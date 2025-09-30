using MediatR;
using WolverineSample.Api.Data;
using WolverineSample.Api.Features.Todos.Commands;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Handlers;

public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoItem>
{
    private readonly AppDbContext _context;

    public CreateTodoCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodoItem> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = new TodoItem
        {
            Title = request.Title,
            Description = request.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.TodoItems.Add(todo);
        await _context.SaveChangesAsync(cancellationToken);

        return todo;
    }
}