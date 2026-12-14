using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CorrelationService : ICorrelationService
    {

        private readonly IIncidentService _incidentService;

        public CorrelationService(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }
        public async Task<Incident?> CorrelateAlertsToIncident (string traceId)
        {
            var incident = await _incidentService.GetByAlertTraceId(traceId);

            return incident;

        }

    }
}
