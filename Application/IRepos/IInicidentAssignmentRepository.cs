using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IInicidentAssignmentRepository
    {
        Task CreateIncidentAssignmentAsync(IncidentAssignment assignment);

        Task UpdateIncidentAssignmentAsync(IncidentAssignment assignment);

        Task<List<IncidentAssignment>> GetAllAssignmentsAsync();

        Task<IncidentAssignment?> GetAssignmentFromIncidentAsync(Guid incidentId);
    }
}
