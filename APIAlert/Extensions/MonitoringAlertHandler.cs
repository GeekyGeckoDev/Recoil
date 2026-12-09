using Application.IServices;
using Domain.Enums;
using Monitoring.Contracts.APIS;
using Monitoring.Contracts.Events;
using Shared.DTOs.Requests;

namespace APIAlert.Extensions
{
    public class MonitoringAlertHandler : IMonitoringAlertHandler
    {
        private readonly IAlertService _service;

        private readonly ISignalRMonitoringAlert _alert;

        public MonitoringAlertHandler(IAlertService service, ISignalRMonitoringAlert alert)
        {
            _service = service;
            _alert = alert;
        }
        public async Task CreateHttpAlertAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken)
        {
            var request = new CreateAlertRequest
            {
                ImpactAtFireTime = ServiceStatus.Low,
                Message = $"HTTP 400 detected: {monitoringEvent.Method} {monitoringEvent.Path}",
                MessageFingerprint = $"{monitoringEvent.Method}:{monitoringEvent.Path}:400",
                FiredAt = monitoringEvent.StartTime,
                Source = AlertSource.Internal
            };
            Guid alertId = await _service.CreateAlertAsync(request, cancellationToken);

            await _alert.NotifyAlertAsync(monitoringEvent, cancellationToken, alertId);

        }

        public async Task ProcessHttpEventAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken)
        {

        }
    }
}
