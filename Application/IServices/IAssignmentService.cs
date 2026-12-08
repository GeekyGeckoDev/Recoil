using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IAssignmentService
    {
        Task CreateIncidentAssignmentAsync(IncidentAssignment assignment);

        Task UpdateIncidentAssignmentAsync(IncidentAssignment assignment);

        Task<IncidentAssignment> GetAssignmentFromIncidentAsync(Guid incidentId);

        Task<List<IncidentAssignment>> GetAssignmentsByIncidentIdAsync(Guid incidentId);

        Task<List<IncidentAssignment>> GetAssignmentsByUserId(Guid userId);
    }
}
