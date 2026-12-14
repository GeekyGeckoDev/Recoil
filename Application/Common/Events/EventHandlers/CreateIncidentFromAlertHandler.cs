using Application.IRepos;
using Application.IServices;
using Application.SharedOrchestration;
using Domain.Entities;
using Domain.Enums;
using Domain.Events.Alerts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Events.EventHandlers
{
    public class CreateIncidentFromAlertHandler : IDomainEventHandler<AlertCreatedEvent>
    {

        private readonly IIncidentRepository _incidentRepository;
        private readonly IAssignmentManager _assignmentManager;

        private readonly IIncidentAutomaticService _automaticService;

        private readonly IAlertIncidentOrchestration _orchestration;

        private readonly IPlaybookService _playbookService;

        public CreateIncidentFromAlertHandler(IIncidentRepository incidentRepository, IAssignmentManager assignmentManager, IPlaybookService playbookService, ICorrelationService correlationService, IAlertIncidentOrchestration orchestration, IIncidentAutomaticService automaticService)
        {
            _incidentRepository = incidentRepository;
            _assignmentManager = assignmentManager;
            _automaticService = automaticService;
            _playbookService = playbookService;
            _orchestration = orchestration;

        }
        public async Task HandleAsync(AlertCreatedEvent domainEvent, CancellationToken cancellation = default)
        {
            var alert = domainEvent.Alert;

            var correlatedincident = await _orchestration.EvaluateAndProcessCorrelationAsync(domainEvent.Alert.TraceId, domainEvent.Alert.SessionId, domainEvent.Alert.IpAddress);

            if(correlatedincident != null)
            {
                await _automaticService.AddCorrelatedAlertAsync(correlatedincident, alert);

            }

            else
            {

                var incident = new Incident
                {
                    Id = Guid.NewGuid(),
                    Title = $"Alert from {alert.Source}",
                    Description = alert.Message,
                    Source = alert.Source.ToString(),
                    StartDateTime = alert.FiredAt.UtcDateTime,
                    Impact = alert.ServiceStatusAtFireTime,
                    Status = IncidentStatus.Investigating,

                    CorrelatedAlerts = new List<Alert> { alert }
                };

                await _incidentRepository.CreateIncidentAsync(incident);

                var assignment = await _assignmentManager.HandleAssignmentCreationAsync(incident);

                incident.Assignments ??= new List<IncidentAssignment>();
                incident.Assignments.Add(assignment);

            }

        }

    }
}
