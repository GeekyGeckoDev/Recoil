using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface ISignalRMonitoringAlert
    {
        Task NotifyAlertAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken, Guid alertId);
    }
}
