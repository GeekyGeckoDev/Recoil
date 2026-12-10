using Domain.Entities;
using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IEvaluateStateManager
    {
      Task<bool> GetOrCreateEvaluationStateAsync(
      AlertConfig config,
      string correlationKey,
      DateTimeOffset eventTime, HttpRequestMonitoringEvent monitoringEvent,
      CancellationToken cancellationToken);
    }
}
