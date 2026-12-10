using Application.IServices;
using Domain.Entities;
using Domain.Enums;
using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class EvaluationValidator : IEvaluationValidator
    {
        public bool EvaluateThreshold(
  AlertEvaluationState state,
  AlertConfig config,
  HttpRequestMonitoringEvent monitoringEvent)
        {
            bool isFailure = config.Comparison switch
            {
                AlertComparison.Equal =>
                    monitoringEvent.ResponseStatus == config.AlertValue,

                AlertComparison.GreaterThan =>
                    monitoringEvent.ResponseStatus > (config.AlertValue),

                AlertComparison.GreaterThanOrEqual =>
                    monitoringEvent.ResponseStatus >= (config.AlertValue),

                AlertComparison.LessThan =>
                    monitoringEvent.ResponseStatus < (config.AlertValue),

                AlertComparison.LessThanOrEqual =>
                    monitoringEvent.ResponseStatus <= (config.AlertValue),

                _ => false
            };

            if (isFailure)
            {
                state.ConsecutiveFailures++;
                state.ConsecutiveSuccesses = 0;
            }
            else
            {
                state.ConsecutiveSuccesses++;
                state.ConsecutiveFailures = 0;
            }

            state.LastEvaluatedAt = DateTime.UtcNow;
            state.ModifiedAt = DateTime.UtcNow;

            if (!state.IsTriggered &&
                state.ConsecutiveFailures >= config.FailureThreshold)
            {
                state.IsTriggered = true;
                return true;
            }

            return false;
        }
    }
}
