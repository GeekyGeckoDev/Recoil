using Monitoring.Domain.Entites;

namespace Monitoring.Application.IRepos
{
    public interface IMonitoringEventRepository
    {
        Task AddRangeAsync(
            IEnumerable<MonitoringEventRecord> events,
            CancellationToken cancellationToken);

        Task CreateMonitoringEventAsync(MonitoringEventRecord eventRecord);
    }
}
