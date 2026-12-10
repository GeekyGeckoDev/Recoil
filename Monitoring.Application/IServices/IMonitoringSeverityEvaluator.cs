using Monitoring.Contracts.Events;
using Monitoring.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.IServices
{
    public interface IMonitoringSeverityEvaluator
    {
        Task<MonitoringSeverity> EvaluateSeverityAsync(
                   HttpRequestMonitoringEvent monitoringEvent,
                   CancellationToken cancellationToken);

    }
}
