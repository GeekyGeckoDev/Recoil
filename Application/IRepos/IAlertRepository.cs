using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IAlertRepository
    {
        Task<Guid> CreateAlertAsync(Alert alert);

        Task UpdateAlertAsync(Alert alert);

        Task<Alert> GetAlertByIdAsync(Guid id);

        Task<List<Alert>> GetAllAlertsAsync();

        Task<List<Alert>> GetByTraceSessionIP(
      string? traceId,
      Guid? sessionId,
      string? ip);
    }
}
