using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IncidentService : IIncidentService
    {
        private readonly IIncidentRepository _incidentRepository;

        public IncidentService(IIncidentRepository incidentRepository)
        {
            _incidentRepository = incidentRepository;
        }

        public async Task<List<Incident>> GetAllIncidentsAsync ()
        {
            return await _incidentRepository.GetAllIncidentsAsync();
        }

        public async Task<Incident?> GetByAlertTraceId (string traceId)
        {
           return await _incidentRepository.GetByAlertTraceId(traceId);
        }

        public async Task<Incident> GetIncidentByIdAsync (Guid incidentId)
        {
            return await _incidentRepository.GetIncidentById(incidentId);
            
        }

        public async Task UpdateIncidentAsync(Incident incident)
        {
            await _incidentRepository.UpdateIncidentAsync(incident);
        }

        public async Task<Incident> GetByAlertId (Guid alertId)
        {
           return await _incidentRepository.GetByAlertId(alertId);
        }
    }
}
