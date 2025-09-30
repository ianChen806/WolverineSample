using MediatR;
using WolverineSample.Api.Models;

namespace WolverineSample.Api.Features.Todos.Queries;

public record GetAllTodosQuery : IRequest<List<TodoItem>>;