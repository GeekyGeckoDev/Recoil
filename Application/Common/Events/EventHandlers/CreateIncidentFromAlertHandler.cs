using Application.IRepos;
using Application.IServices;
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

        public CreateIncidentFromAlertHandler(IIncidentRepository incidentRepository, IAssignmentManager assignmentManager)
        {
            _incidentRepository = incidentRepository;
            _assignmentManager = assignmentManager;

        }
        public async Task HandleAsync(AlertCreatedEvent domainEvent, CancellationToken cancellation = default)
        {
            var alert = domainEvent.Alert;

            var incident = new Incident
            {
                Id = Guid.NewGuid(),

                Title = $"Alert from {alert.Source}",
                Description = alert.Message,
                Source = alert.Source.ToString(),
                StartDateTime = alert.FiredAt.UtcDateTime,
                Impact = alert.ServiceStatusAtFireTime,
                Status = IncidentStatus.Investigating
            };

            alert.IncidentId = incident.Id;
            alert.Incident = incident;

            await _incidentRepository.CreateIncidentAsync(incident);

            var assignment = await _assignmentManager.HandleAssignmentCreationAsync(incident);

            alert.Assignment = assignment;

            incident.Assignments ??= new List<IncidentAssignment>();
            incident.Assignments.Add(assignment);
        }

    }
}
