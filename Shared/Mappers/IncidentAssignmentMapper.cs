using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class IncidentAssignmentMapper
    {
        public static IncidentAssignmentDto ToDto (IncidentAssignment assignment)
        {
            return new IncidentAssignmentDto
            {
                IncidentId = assignment.IncidentId,
                IncidentTitle = assignment.Incident.Title,
                IncidentStatus = assignment.Incident.Status,
                AssignedAt = assignment.AssignedAt
            };
        }
    }
}
