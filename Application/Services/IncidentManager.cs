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

        public IncidentManager(IIncidentService incidentService, IUserGetService userGetService)
        {
            _incidentService = incidentService;
            _userGetService = userGetService;
        }

        public async Task<IncidentInfoDto> GetIncidentByIdAsync (Guid incidentId)
        {
            var incident = await _incidentService.GetIncidentByIdAsync(incidentId);
            return (IncidentMapper.ToInfoDto(incident));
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
    }
}
