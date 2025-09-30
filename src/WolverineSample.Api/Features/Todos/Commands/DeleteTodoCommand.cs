using MediatR;

namespace WolverineSample.Api.Features.Todos.Commands;

public record DeleteTodoCommand(int Id) : IRequest<bool>;