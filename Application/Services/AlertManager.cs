using Application.IServices;
using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AlertManager : IAlertManager
    {
        private readonly IAlertService _alertService;

        public AlertManager(IAlertService alertService)
        {
            _alertService = alertService;
        }

        public async Task UpdateAlertAsync (AlertDto dto, Guid alertId)
        {
            var alert = await _alertService.GetAlertByIdAsync(alertId);

            alert.AcknowledgedAt = dto.AcknowledgedAt;
            alert.AcknowledgedBy = dto.AcknowledgedBy;
   

            await _alertService.UpdateAlertAsync(alert);
        }
    }
}
