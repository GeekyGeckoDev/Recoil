using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.SharedOrchestration
{
    public interface IAlertIncidentOrchestration
    {
        Task<Incident?> EvaluateAndProcessCorrelationAsync(
      string? traceId,
      Guid? sessionId,
      string? ip);
    }
}
