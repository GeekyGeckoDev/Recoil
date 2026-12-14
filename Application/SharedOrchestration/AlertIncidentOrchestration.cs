using Application.IServices;
using Application.Services;
using Domain.Entities;
using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.SharedOrchestration
{
    public class AlertIncidentOrchestration
    {
        private readonly IIncidentManager _incidentManager;

        private readonly IIncidentAutomaticService _incidentAutomatic;

        private readonly IAlertManager _alertManager;

        public AlertIncidentOrchestration(IIncidentManager incidentManager, AlertManager alertManager, IIncidentAutomaticService incidentAutomatic)
        {
            _incidentManager = incidentManager;
            _alertManager = alertManager;
            _incidentAutomatic = incidentAutomatic;
        }

        public async Task<Incident?> EvaluateAndProcessCorrelationAsync(
      string? traceId,
      Guid? sessionId,
      string? ip)
        {
            var correlatedAlerts = await _alertManager.GetByTraceSessionIP(traceId, sessionId, ip);

            if (correlatedAlerts != null)
            {
                var alert = correlatedAlerts.First();

                var incident = await _incidentManager.GetByAlertIdAsync(alert.Id);

                return incident;



            }

            else return null;
        }
    }
}
