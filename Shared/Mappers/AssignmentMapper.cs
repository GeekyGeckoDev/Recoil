using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class AssignmentMapper
    {
        public static IncidentAssignmentDto ToDto (IncidentAssignment assignment, Incident incident)
        {
            return new IncidentAssignmentDto
            {
                IncidentId = assignment.IncidentId,
                IncidentTitle = incident.Title,
                IncidentStatus = incident.Status,
                AssignedAt = assignment.AssignedAt
            };
        }

        public static AssignmentInfoDto ToInfoDto(IncidentAssignment assignment)
        {
            return new AssignmentInfoDto
            {
                Id = assignment.Id,
                IncidentId = assignment.IncidentId,
                EmployeeId = assignment.EmployeeId,
                AssignedAt = assignment.AssignedAt,
                AssignedBy = assignment.AssignedBy
            };
        }

        public static List<AssignmentInfoDto> ToDtoList(ICollection<IncidentAssignment> assignments)
        {
            List<AssignmentInfoDto> dtos = new List<AssignmentInfoDto>();
            foreach (var assignment in assignments)
            {
                dtos.Add(ToInfoDto(assignment));
            }
            return dtos;
        }
    }
}
