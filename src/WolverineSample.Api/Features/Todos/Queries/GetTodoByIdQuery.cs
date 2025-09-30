using MediatR;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Queries;

public record GetTodoByIdQuery(int Id) : IRequest<TodoItem?>;