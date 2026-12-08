using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IIncidentService
    {
        Task<Incident> GetIncidentFromAlert(Guid alertId, CancellationToken cancellationToken);

        Task<List<Incident>> GetAllIncidentsAsync();

        Task<Incident> GetIncidentByIdAsync(Guid incidentId);

        Task UpdateIncidentAsync(Incident incident);
    }
}
