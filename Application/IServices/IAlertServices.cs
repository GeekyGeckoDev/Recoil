using Domain.Entities;
using Domain.Enums;
using Shared.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IAlertService
    {
        Task<Guid> CreateAlertAsync(
            CreateAlertRequest request, CancellationToken cancellationToken);

        Task UpdateAlertAsync(Alert alert);

        Task<Alert> GetAlertByIdAsync(Guid alertId);

        Task<List<Alert>> GetAllAlertsAsync();

        Task<List<Alert>> GetByTraceSessionIP(
      string? traceId,
      Guid? sessionId,
      string? ip);
    }
}
