using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AssignmentManager : IAssignmentManager
    {
        private readonly IIncidentAssignmentService _assignmentService;

        private readonly IIncidentService _incidentService;

        private readonly IAlertManager _alertManager;

        private readonly IUnitOfWork _unitOfWork;


        public AssignmentManager(IIncidentAssignmentService assignmentService, IIncidentService incidentService,IAlertManager alertManager, IUnitOfWork unitOfWork)
        {
            _assignmentService = assignmentService;
            _incidentService = incidentService;
            _alertManager = alertManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<IncidentAssignment> HandleAssignmentCreationAsync (Incident incident)
        {
            var assignment = new IncidentAssignment
            {
                IncidentId = incident.Id
            };

            incident.Assignments.Add(assignment);

            await _assignmentService.CreateIncidentAssignmentAsync(assignment);

            return assignment;
        }

        public async Task UpdateIncidentAssignmentAsync(IncidentUpdateAssignmentDto dto, Guid userId, Guid alertId, CancellationToken cancellationToken)
        {
            await _unitOfWork.ExecuteAsync(async () =>
            {
                var incident = await _incidentService.GetIncidentFromAlert(alertId, cancellationToken);
                var assignment = await _assignmentService.GetAssignmentFromIncidentAsync(incident.Id);

                var alertDto = new AlertDto
                {
                    AcknowledgedAt = DateTime.UtcNow,
                    AcknowledgedBy = userId
                };



                await _alertManager.UpdateAlertAsync(alertDto, alertId);

                assignment.EmployeeId = dto.EmployeeId;
                assignment.AssignedBy = userId;
                assignment.AssignedAt = DateTime.UtcNow;

                await _assignmentService.UpdateIncidentAssignmentAsync(assignment);


            }, cancellationToken);


        }
    }
}

