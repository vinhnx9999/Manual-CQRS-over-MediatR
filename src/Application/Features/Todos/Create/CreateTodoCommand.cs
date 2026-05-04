
using TMS.Application.Abstractions.Messaging;
using TMS.Domain.Common;

namespace TMS.Application.Features.Todos.Create;
public sealed record CreateTodoCommand(string Title, string? Description) : ICommand<Result<CreateTodoResponse>>;

public sealed record CreateTodoResponse(Guid Id, string Title, string? Description);
