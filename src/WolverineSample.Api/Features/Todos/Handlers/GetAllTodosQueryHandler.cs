using MediatR;
using Microsoft.EntityFrameworkCore;
using WolverineSample.Api.Data;
using WolverineSample.Api.Features.Todos.Queries;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Handlers;

public class GetAllTodosQueryHandler : IRequestHandler<GetAllTodosQuery, List<TodoItem>>
{
    private readonly AppDbContext _context;

    public GetAllTodosQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodoItem>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
    {
        return await _context.TodoItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}