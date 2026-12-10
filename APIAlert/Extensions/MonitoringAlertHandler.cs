using Application.IServices;
using Domain.Enums;
using Monitoring.Contracts.APIS;
using Monitoring.Contracts.Events;
using Shared.DTOs.Requests;

namespace APIAlert.Extensions
{
    public class MonitoringAlertHandler : IMonitoringAlertHandler
    {
        private readonly IAlertManager _alertManager;

        private readonly IEvaluateStateManager _stateManager;

        private readonly IConfigService _configService;

        private readonly ISignalRMonitoringAlert _alert;

        public MonitoringAlertHandler(IAlertManager alertManager,IEvaluateStateManager stateManager,IConfigService configService, ISignalRMonitoringAlert alert)
        {
            _alertManager = alertManager;
            _stateManager = stateManager;
            _configService = configService;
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

        

            Guid alertId = await _alertManager.CreateAlertAsync(monitoringEvent.ResponseStatus, request, cancellationToken);

            await _alert.NotifyAlertAsync(monitoringEvent, cancellationToken, alertId);

        }

        public async Task ProcessHttpEventAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken)
        {
            var config = await _configService.GetConfigByAlertValueAsync(monitoringEvent.ResponseStatus);

            await _stateManager.GetOrCreateEvaluationStateAsync(config, config.CorrelationStrategy.ToString(), monitoringEvent.StartTime, monitoringEvent, cancellationToken);



        }
    }
}
