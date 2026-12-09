using Domain.Enums;
using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface ICorrelationKeyProvider
    {
        string GetCorrelationKey(
            HttpRequestMonitoringEvent monitoringEvent,
            CorrelationStrategy strategy);
    }
}
