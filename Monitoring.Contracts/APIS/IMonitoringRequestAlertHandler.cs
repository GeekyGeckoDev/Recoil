using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Contracts.APIS
{
    public interface IMonitoringRequestAlertHandler
    {
        Task CreateHttpAlertAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken);
        Task ProcessHttpEventAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken);
    }
}
