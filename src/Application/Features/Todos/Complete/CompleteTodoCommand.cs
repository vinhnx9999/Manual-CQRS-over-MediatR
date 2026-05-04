
using TMS.Application.Abstractions.Messaging;

namespace TMS.Application.Features.Todos.Complete;
public sealed record CompleteTodoCommand(Guid Id) : ICommand;
