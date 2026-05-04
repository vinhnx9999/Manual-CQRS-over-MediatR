
using TMS.Application.Abstractions.Messaging;

namespace TMS.Application.Features.Todos.Update;
public sealed record UpdateTodoCommand(Guid Id, string Title, string? Description) : ICommand;
