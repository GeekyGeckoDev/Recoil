using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.IRepos
{
    public interface IMIUnitOfWork
    {

        Task BeginAsync(CancellationToken ct = default);

        Task CommitAsync(CancellationToken ct = default);

        Task RollbackAsync(CancellationToken ct = default);

        Task<int> SaveChangesAsync(CancellationToken ct = default);

        Task ExecuteAsync(
    Func<Task> operation,
    CancellationToken ct = default);
    }
}
