using MediatR;
using WolverineSample.Api.Data;
using WolverineSample.Api.Features.Todos.Commands;

namespace WolverineSample.Api.Features.Todos.Handlers;

public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteTodoCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _context.TodoItems.FindAsync(new object[] { request.Id }, cancellationToken);

        if (todo == null)
            return false;

        _context.TodoItems.Remove(todo);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}