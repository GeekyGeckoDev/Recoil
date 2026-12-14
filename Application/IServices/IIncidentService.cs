using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IIncidentService
    {

        Task<List<Incident>> GetAllIncidentsAsync();

        Task<Incident> GetIncidentByIdAsync(Guid incidentId);

        Task<Incident?> GetByAlertTraceId(string traceId);

        Task UpdateIncidentAsync(Incident incident);

        Task<Incident> GetByAlertId(Guid alertId);
    }
}
