using Application.IServices;
using Domain.Entities;
using Monitoring.Contracts.Events;
using Shared.DTOs;
using Shared.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AlertManager : IAlertManager
    {
        private readonly IAlertService _alertService;

        private readonly IConfigService _configService;

        public AlertManager(IAlertService alertService, IConfigService configService)
        {
            _alertService = alertService;
            _configService = configService;
        }

        public async Task UpdateAlertAsync (AlertDto dto, Guid alertId)
        {
            var alert = await _alertService.GetAlertByIdAsync(alertId);

            alert.AcknowledgedAt = dto.AcknowledgedAt;
            alert.AcknowledgedBy = dto.AcknowledgedBy;
   

            await _alertService.UpdateAlertAsync(alert);
        }

        public async Task<Guid> CreateAlertAsync (CreateAlertRequest request, CancellationToken cancellation)
        {

            return await _alertService.CreateAlertAsync(request, cancellation);

        }

        public async Task<List<Alert>> GetByTraceSessionIP(
      string? traceId,
      Guid? sessionId,
      string? ip)
        {
           return  await _alertService.GetByTraceSessionIP(traceId, sessionId, ip);
        }
    }
}
