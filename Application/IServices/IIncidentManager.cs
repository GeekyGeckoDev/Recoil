using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IIncidentManager
    {
        Task<List<IncidentTableviewDto>> GetIncidentsFromUserIdAsync(Guid userId);

        Task<IncidentInfoDto> GetIncidentByIdAsync(Guid incidentId);

        Task<List<IncidentTableviewDto>> GetIncidentsRoleBaseAsync(Guid userId);

        Task UpdateIncidentAsync(Guid modifyerId, IncidentUpdateDto dto, CancellationToken cancellationToken);

        Task<Incident> GetByAlertIdAsync(Guid alertId);
    }
}
