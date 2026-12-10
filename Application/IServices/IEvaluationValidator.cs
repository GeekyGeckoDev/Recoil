using Domain.Entities;
using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IEvaluationValidator
    {
        bool EvaluateThreshold(
  AlertEvaluationState state,
  AlertConfig config,
  HttpRequestMonitoringEvent monitoringEvent);
    }
}
