using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IMonitoringAlertHandler
    {
        Task CreateHttpAlertAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken);

        Task ProcessHttpEventAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken);
    }
}
