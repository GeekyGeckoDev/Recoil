using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using Domain.Enums;
using Shared.DTOs;
using Shared.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AssignmentManager : IAssignmentManager
    {
        private readonly IAssignmentService _assignmentService;

        private readonly IIncidentService _incidentService;

        private readonly IAlertManager _alertManager;

        private readonly IUserGetService _userGetService;

        private readonly IUnitOfWork _unitOfWork;


        public AssignmentManager(IAssignmentService assignmentService, IIncidentService incidentService,IAlertManager alertManager,IUserGetService userGetService, IUnitOfWork unitOfWork)
        {
            _assignmentService = assignmentService;
            _incidentService = incidentService;
            _alertManager = alertManager;
            _userGetService = userGetService;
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

        public async Task UpdateIncidentAssignmentAsync(AssignmentUpdateDto dto, Guid userId, Guid alertId, CancellationToken cancellationToken)
        {
            //await _unitOfWork.ExecuteAsync(async () =>
            //{
            //    var incident = await _incidentService.GetIncidentFromAlert(alertId, cancellationToken);
            //    var assignment = await _assignmentService.GetAssignmentFromIncidentAsync(incident.Id);

            //    var alertDto = new AlertDto
            //    {
            //        AcknowledgedAt = DateTime.UtcNow,
            //        AcknowledgedBy = userId
            //    };



            //    await _alertManager.UpdateAlertAsync(alertDto, alertId);

            //    assignment.EmployeeId = dto.EmployeeId;
            //    assignment.AssignedBy = userId;
            //    assignment.AssignedAt = DateTime.UtcNow;

            //    await _assignmentService.UpdateIncidentAssignmentAsync(assignment);


            //}, cancellationToken);


        }

        public async Task<List<AssignmentInfoDto>> GetAssignmentsByIncidentIdAsync(Guid requestingUserId, Guid incidentId)
        {
            var assignments = await _assignmentService.GetAssignmentsByIncidentIdAsync(incidentId);
            var assignmentDtos = new List<AssignmentInfoDto>();

            if (assignments == null || assignments.Count == 0)
            {
                throw new ArgumentException("No assignments found for the given incident ID.");
            }

            if (requestingUserId == Guid.Empty)
            {
                throw new ArgumentException("Requesting user ID cannot be empty.");
            }

            var requestingUser = await _userGetService.GetUserByIdAsync(requestingUserId);

            if (requestingUser.Role != Role.Administrator && requestingUser.Role != Role.SecurityAnalyst && requestingUser.Role != Role.IncidentResponder)
            {
                throw new UnauthorizedAccessException("You do not have permission to view assignments for this incident.");
            }
            foreach (var assignment in assignments)
            {
                var incident = await _incidentService.GetIncidentByIdAsync(assignment.IncidentId);
                var assignmentDto = AssignmentMapper.ToInfoDto(assignment);
                var assigningUser = await _userGetService.GetUserByIdAsync(assignment.AssignedBy);
                var employeeUser = await _userGetService.GetUserByIdAsync(assignment.EmployeeId);
                assignmentDto.AssignedByName = assigningUser.FirstName + " " + assigningUser.LastName;
                assignmentDto.EmployeeName = employeeUser.FirstName + " " + employeeUser.LastName;
                assignmentDtos.Add(assignmentDto);
            }
            return assignmentDtos;
        }

        public async Task<List<IncidentAssignmentDto>> GetIncidentAssignmentsByUserId (Guid requestingUserId, Guid userId)
        {
            var requestingUser = await _userGetService.GetUserByIdAsync(requestingUserId);
             if(requestingUser.Role != Role.Administrator && requestingUserId != userId)
                throw new UnauthorizedAccessException("You do not have permission to view this user's assignments.");

             if(requestingUser == null || userId == null)
                throw new ArgumentException("Invalid user ID.");

            var assignments = await _assignmentService.GetAssignmentsByUserId(userId);
            var assignmentDtos = new List<IncidentAssignmentDto>();

            foreach (var assignment in assignments)
            {
                var incident = await _incidentService.GetIncidentByIdAsync(assignment.IncidentId);
                var assignmentDto = AssignmentMapper.ToDto(assignment, incident);
                var assigningUser = await _userGetService.GetUserByIdAsync(assignment.AssignedBy);
                assignmentDto.AssignedBy = assigningUser.FirstName + " " + assigningUser.LastName;
                assignmentDtos.Add(assignmentDto);
            }

            return assignmentDtos;
        }
    }
}

