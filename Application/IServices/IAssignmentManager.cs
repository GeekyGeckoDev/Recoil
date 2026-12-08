using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IAssignmentManager
    {
        Task<IncidentAssignment> HandleAssignmentCreationAsync(Incident incident);

        Task UpdateIncidentAssignmentAsync(AssignmentUpdateDto dto, Guid userId, Guid alertId, CancellationToken cancellationToken);

        Task<List<IncidentAssignmentDto>> GetIncidentAssignmentsByUserId(Guid requestingUser, Guid userId);

        Task<List<AssignmentInfoDto>> GetAssignmentsByIncidentIdAsync(Guid requestingUserId, Guid incidentId);


    }
}
