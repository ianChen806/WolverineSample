using MediatR;
using WolverineSample.Api.Data;
using WolverineSample.Api.Features.Todos.Queries;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Handlers;

public class GetTodoByIdQueryHandler : IRequestHandler<GetTodoByIdQuery, TodoItem?>
{
    private readonly AppDbContext _context;

    public GetTodoByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodoItem?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.TodoItems.FindAsync(new object[] { request.Id }, cancellationToken);
    }
}