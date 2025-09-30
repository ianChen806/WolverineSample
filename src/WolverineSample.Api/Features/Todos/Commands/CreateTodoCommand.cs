using MediatR;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Commands;

public record CreateTodoCommand(string Title, string? Description) : IRequest<TodoItem>;