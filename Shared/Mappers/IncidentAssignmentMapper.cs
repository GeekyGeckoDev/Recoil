using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class IncidentAssignmentMapper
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
    }
}
