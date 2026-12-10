using Domain.Events;
using Monitoring.Application.IServices;
using Monitoring.Contracts.APIS;
using Monitoring.Contracts.Events;
using Monitoring.Domain.Enums;
using Shared.DTOs.Requests;

namespace APIMonitoring.Extensions
{
    public class MonitoringSeverityEvaluator : IMonitoringSeverityEvaluator
    {

        private readonly IMonitoringRequestAlertHandler _alertHandler;

        public MonitoringSeverityEvaluator(IMonitoringRequestAlertHandler alertHandler)
        {
            _alertHandler = alertHandler;
            
        }
        public async Task<MonitoringSeverity> EvaluateSeverityAsync(
     HttpRequestMonitoringEvent monitoringEvent,
     CancellationToken cancellationToken)
        {
            await _alertHandler.ProcessHttpEventAsync(
                monitoringEvent, cancellationToken);

            if (monitoringEvent.ResponseStatus >= 500)
                return MonitoringSeverity.SecurityEvent;

            if (monitoringEvent.ResponseStatus >= 400)
                return MonitoringSeverity.Warning;

            return MonitoringSeverity.Normal;
        }
    }
}
