using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using Domain.Enums;
using Domain.Events.Alerts;
using Shared.DTOs.Requests;
using Shared.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AlertService(
    IAlertRepository alertRepository,
    IUnitOfWork unitOfWork) : IAlertService
    {
        public async Task<Guid> CreateAlertAsync(
      CreateAlertRequest request,
      CancellationToken cancellationToken)
        {
            Guid alertId = Guid.Empty;

            await unitOfWork.ExecuteAsync(async () =>
            {
                var alert = AlertOperations.Create(AlertMapper.ToAlert(request));


                await alertRepository.CreateAlertAsync(alert);

                alertId = alert.Id;

            }, cancellationToken);

            return alertId;
        }

        public async Task UpdateAlertAsync(Alert alert)
        {
            await alertRepository.UpdateAlertAsync(alert);
        }

        public async Task<Alert> GetAlertByIdAsync (Guid alertId)
        {
            return await alertRepository.GetAlertByIdAsync(alertId);
        }

        public async Task<List<Alert>> GetAllAlertsAsync ()
        {
            return await alertRepository.GetAllAlertsAsync();
        }

        public async Task<List<Alert>> GetByTraceSessionIP(
      string? traceId,
      Guid? sessionId,
      string? ip)
        {
           return await alertRepository.GetByTraceSessionIP(traceId, sessionId, ip);
        }
    }
}
