
using Monitoring.Domain.Entites;

namespace Monitoring.Application.Interfaces.Repositories
{
    public interface IMonitoringEventRepository
    {
        Task AddRangeAsync(
            IEnumerable<MonitoringEventRecord> events,
            CancellationToken cancellationToken);

        Task CreateMonitoringEventAsync(MonitoringEventRecord eventRecord);
    }
}
