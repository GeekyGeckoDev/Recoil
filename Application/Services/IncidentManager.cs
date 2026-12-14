using Application.IRepos;
using Application.IServices;
using Domain.Enums;
using Shared.DTOs;
using Shared.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IncidentManager : IIncidentManager
    {
        private readonly IIncidentService _incidentService;

        private readonly IUserGetService _userGetService;

        private readonly IAssignmentService _assignmentService;

        private readonly IImpactChangeManager _impactChangeManager;

        private readonly IUnitOfWork _unitOfWork;

        public IncidentManager(IIncidentService incidentService, IUserGetService userGetService, IAssignmentService assignmentService,IImpactChangeManager impactChangeManager ,IUnitOfWork unitOfWork)
        {
            _incidentService = incidentService;
            _userGetService = userGetService;
            _assignmentService = assignmentService;
            _impactChangeManager = impactChangeManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<IncidentInfoDto> GetIncidentByIdAsync (Guid incidentId)
        {
            var incident = await _incidentService.GetIncidentByIdAsync(incidentId);
            var assignments = await _assignmentService.GetAssignmentsByIncidentIdAsync(incidentId);
            incident.Assignments = assignments;
            var incidentDto = IncidentMapper.ToInfoDto(incident);
            foreach (var assignment in incidentDto.Assignments)
            {
                var user = await _userGetService.GetUserByIdAsync(assignment.EmployeeId);

                if (user != null)
                {
                    assignment.EmployeeName = user.FirstName + " " + user.LastName;
                }

                var assigningUser = await _userGetService.GetUserByIdAsync(assignment.AssignedBy);
                if (assigningUser != null)
                {
                    assignment.AssignedByName = assigningUser.FirstName + " " + assigningUser.LastName;
                }
            }
            return incidentDto;
        }

        public async Task<List<IncidentTableviewDto>> GetIncidentsRoleBaseAsync (Guid userId)
        {
            var user = await _userGetService.GetUserByIdAsync(userId);

            var allIncidents = await _incidentService.GetAllIncidentsAsync();

            var incidents = new List<IncidentTableviewDto>();

            switch (user.Role)
            {
                case Role.IncidentResponder:
                    incidents = allIncidents
                              .Where(item => item.Assignments
                                .Any(assignment => assignment.EmployeeId == userId))
                            .Select(IncidentMapper.ToTableViewDto)
                            .ToList();
                    break;

                case Role.SecurityAnalyst:
                    incidents = allIncidents
                            .Select(IncidentMapper.ToTableViewDto)
                            .ToList();
                    break;
                case Role.Administrator:
                    incidents = allIncidents
                            .Select(IncidentMapper.ToTableViewDto)
                            .ToList();
                    break;

            }

            return incidents;

        }

        public async Task<List<IncidentTableviewDto>> GetIncidentsFromUserIdAsync(Guid userId)
        {
            var allIncidents = await _incidentService.GetAllIncidentsAsync();

            foreach (var item in allIncidents)
            {
                Console.WriteLine($"Incident: {item.Id}");
                Console.WriteLine($"Assignments count: {item.Assignments.Count}");

                foreach (var assignment in item.Assignments)
                {
                    Console.WriteLine($"EmployeeId: {assignment.EmployeeId}");
                    Console.WriteLine($"Target userId: {userId}");
                    Console.WriteLine($"Match: {assignment.EmployeeId == userId}");
                }
            }

            var incidents = allIncidents
                .Where(item => item.Assignments
                    .Any(assignment => assignment.EmployeeId == userId))
                .Select(IncidentMapper.ToTableViewDto)
                .ToList();

            return incidents;
        }

        public async Task UpdateIncidentAsync (Guid modifyerId, IncidentUpdateDto dto, CancellationToken cancellationToken)
        {
            await _unitOfWork.ExecuteAsync(async () =>
            {

                var modifyer = await _userGetService.GetUserByIdAsync(modifyerId);

                if (modifyer == null ||
                 (modifyer.Role != Role.Administrator &&
                  modifyer.Role != Role.SecurityAnalyst &&
                  modifyer.Role != Role.IncidentResponder))
                            {
                                throw new UnauthorizedAccessException(
                                    "User does not have permission to update incidents.");
                }

                var incident = await _incidentService.GetIncidentByIdAsync(dto.Id);

                if (dto.ImpactChanges != null && dto.ImpactChanges.Count > 0)
                {
                    foreach (var impactChangeDto in dto.ImpactChanges)
                    {
                        await _impactChangeManager.CreateImpactChangeAsync(modifyerId, impactChangeDto, incident.Impact);

                        incident.Impact = impactChangeDto.NewImpact;
                    }

                    
                }

                IncidentMapper.UpdateIncidentEntity(incident, dto);
                await _incidentService.UpdateIncidentAsync(incident);


            }, cancellationToken);


        }

        public async Task GetByAlertIdAsync (Guid alertId)
        {
            await _incidentService.GetByAlertId(alertId);
        }
    }
}
