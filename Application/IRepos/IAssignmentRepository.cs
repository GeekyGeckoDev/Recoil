using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IAssignmentRepository
    {
        Task CreateAssignmentAsync(IncidentAssignment assignment);

        Task UpdateAssignmentAsync(IncidentAssignment assignment);

        Task<List<IncidentAssignment>> GetAllAssignmentsAsync();

        Task<IncidentAssignment?> GetAssignmentByIncidentAsync(Guid incidentId);

        Task<List<IncidentAssignment>> GetAssignmentsByIncidentIdAsync(Guid incidentId);


        Task<List<IncidentAssignment>> GetAssignmentsByUserId(Guid userId);
    }
}
