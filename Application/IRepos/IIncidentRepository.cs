using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IIncidentRepository
    {
        Task CreateIncidentAsync(Incident incident);

        Task UpdateIncidentAsync(Incident incident);

        Task<Incident?> GetByAlertTraceId(string traceId);

        Task<Incident> GetIncidentById(Guid id);

        Task<List<Incident>> GetAllIncidentsAsync();

        Task<Incident> GetByAlertId(Guid alertId);

    }
}
