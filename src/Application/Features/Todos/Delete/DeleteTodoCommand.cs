
using TMS.Application.Abstractions.Messaging;

namespace TMS.Application.Features.Todos.Delete;
public sealed record DeleteTodoCommand(Guid Id) : ICommand;
