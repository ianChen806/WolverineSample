using MediatR;
using Microsoft.EntityFrameworkCore;
using WolverineSample.Api.Data;
using WolverineSample.Api.Features.Todos.Commands;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Handlers;

public class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, TodoItem?>
{
    private readonly AppDbContext _context;

    public UpdateTodoCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodoItem?> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _context.TodoItems.FindAsync(new object[] { request.Id }, cancellationToken);

        if (todo == null)
            return null;

        todo.Title = request.Title;
        todo.Description = request.Description;
        todo.IsCompleted = request.IsCompleted;
        todo.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return todo;
    }
}