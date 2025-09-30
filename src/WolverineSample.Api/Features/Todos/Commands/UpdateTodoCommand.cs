using MediatR;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Commands;

public record UpdateTodoCommand(int Id, string Title, string? Description, bool IsCompleted) : IRequest<TodoItem?>;