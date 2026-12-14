using Application.IServices;
using Application.SharedOrchestration;
using Domain.Entities;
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

        private readonly IAlertIncidentOrchestration _orchestration;

        private readonly IIncidentAutomaticService _automaticService;

        public MonitoringAlertHandler(IAlertManager alertManager,IEvaluateStateManager stateManager,IConfigService configService, ISignalRMonitoringAlert alert, IAlertIncidentOrchestration orchestration, IIncidentAutomaticService automaticService)
        {
            _alertManager = alertManager;
            _stateManager = stateManager;
            _configService = configService;
            _alert = alert;
            _orchestration = orchestration;
            _automaticService = automaticService;
        }
        public async Task ProcessHttpEventAsync(
     HttpRequestMonitoringEvent monitoringEvent,
     CancellationToken cancellationToken)
        {
            var incident = await _orchestration.EvaluateAndProcessCorrelationAsync(monitoringEvent.TraceId, monitoringEvent.SessionId, monitoringEvent.IpAddress);

            var config = await _configService.GetConfigByAlertValueAsync(
                monitoringEvent.ResponseStatus);


          var stateId = await _stateManager.GetOrCreateEvaluationStateAsync(
                config,
                config.CorrelationStrategy.ToString(),
                monitoringEvent.StartTime,
                monitoringEvent,
                cancellationToken);

            if (monitoringEvent.ResponseStatus <= 400 && incident != null)
            {
                var incidentEvent = new IncidentMonitoringEvent
                {
                    Id = new Guid(),
                    IncidentId = incident.Id,
                    Method = monitoringEvent.Method,
                    MonitoringEventRecordId = monitoringEvent.EventId,
                    ResponseStatus = monitoringEvent.ResponseStatus,
                    TraceId = monitoringEvent.TraceId,
                    SessionId = monitoringEvent.SessionId,
                    IpAddress = monitoringEvent.IpAddress,
                    CorrelatedAt = monitoringEvent.StartTime,
                    Incident = incident



                };
                await _automaticService.HandleEventCorrelationAsync(incident, incidentEvent);

            }

            else
            {

                var request = new CreateAlertRequest
                {
                    AlertConfigId = config.Id,
                    EvaluationStateId = stateId,
                    ImpactAtFireTime = ServiceStatus.Low,
                    TraceId = monitoringEvent.TraceId,
                    Message = $"HTTP {monitoringEvent.ResponseStatus} detected: {monitoringEvent.Method} {monitoringEvent.Path}",
                    MessageFingerprint = $"{monitoringEvent.Method}:{monitoringEvent.Path}:{monitoringEvent.ResponseStatus}",
                    FiredAt = monitoringEvent.StartTime,
                    Source = AlertSource.Internal
                };

                Guid alertId = await _alertManager.CreateAlertAsync(
                    request,
                    cancellationToken);

                await _alert.NotifyAlertAsync(
                    monitoringEvent,
                    cancellationToken,
                    alertId);

            }


        }
    }
}
