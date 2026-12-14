using Domain.Entities;
using Shared.DTOs;
using Shared.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IAlertManager
    {
        Task UpdateAlertAsync(AlertDto dto, Guid alertId);

        Task<Guid> CreateAlertAsync(CreateAlertRequest request, CancellationToken cancellation);

        Task<List<Alert>> GetByTraceSessionIP(
      string? traceId,
      Guid? sessionId,
      string? ip);
    }
}
