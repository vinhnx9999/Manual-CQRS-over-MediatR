
using TMS.Application.Abstractions.Messaging;
using TMS.Application.Features.Todos.Get;
using TMS.Domain.Common;

namespace TMS.Application.Features.Todos.GetAll;
public sealed record GetAllTodosQuery(int Page = 1, int PageSize = 10) : IQuery<Result<PagedResult<TodoDetailResponse>>>;
