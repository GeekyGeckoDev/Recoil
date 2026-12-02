using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.IServices
{
    public interface IMonitoringEventService
    {
        Task CreateAndAddRangeAsync(IEnumerable<MonitoringEventRecord> events,
            CancellationToken cancellationToken);
    }
}
