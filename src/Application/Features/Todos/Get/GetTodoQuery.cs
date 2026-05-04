
using TMS.Application.Abstractions.Messaging;
using TMS.Domain.Common;

namespace TMS.Application.Features.Todos.Get;
public sealed record GetTodoQuery(Guid Id) : IQuery<Result<TodoDetailResponse>>;

public sealed record TodoDetailResponse(Guid Id, string Title, string? Description, bool IsCompleted, DateTimeOffset? CompletedAt, DateTimeOffset CreatedAt);
