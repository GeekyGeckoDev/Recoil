using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IncidentAutomaticService : IIncidentAutomaticService
    {
        private readonly IIncidentService _incidentService;
        private readonly IIncidentMonitoringEventService _eventService;

        public IncidentAutomaticService(IIncidentService incidentService, IIncidentMonitoringEventService eventService)
        {
            _incidentService = incidentService;
            _eventService = eventService;
        }

        public async Task AddCorrelatedAlertAsync(
      Incident incident,
      Alert alert)
        {
            incident.CorrelatedAlerts ??= new List<Alert>();

            incident.CorrelatedAlerts.Add(alert);

            await _incidentService.UpdateIncidentAsync(incident);
        }

        public async Task HandleEventCorrelationAsync(Incident incident, IncidentMonitoringEvent monitoringEvent)
        {
            await _eventService.CreateMonitoringEventAsync(monitoringEvent);

            await AddCorrelatedEventAsync(incident, monitoringEvent);

        }

        public async Task AddCorrelatedEventAsync(
    Incident incident,
    IncidentMonitoringEvent monitoringEvent)
        {
            incident.MonitoringEvents ??= new List<IncidentMonitoringEvent>();

            incident.MonitoringEvents.Add(monitoringEvent);

            await _incidentService.UpdateIncidentAsync(incident);
        }
    }
}
