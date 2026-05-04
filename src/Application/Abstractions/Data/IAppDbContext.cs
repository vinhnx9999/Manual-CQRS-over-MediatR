
using TMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TMS.Application.Abstractions.Data;
public interface IAppDbContext
{
    DbSet<TodoItem> Todos { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
