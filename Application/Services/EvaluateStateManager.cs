using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class EvaluateStateManager : IEvaluateStateManager
    {

        private readonly IEvaluationStateService _evaluationStateService;

        private readonly IEvaluationValidator _validator;

        private readonly IUnitOfWork _unitOfWork;

        public EvaluateStateManager (IEvaluationStateService evaluationStateService,IEvaluationValidator validator, IUnitOfWork unitOfWork)
        {
            _evaluationStateService = evaluationStateService;
            _validator = validator;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> GetOrCreateEvaluationStateAsync(
      AlertConfig config,
      string correlationKey,
      DateTimeOffset eventTime, HttpRequestMonitoringEvent monitoringEvent,
      CancellationToken cancellationToken)
        {
            bool thresholdReached = false;

            await _unitOfWork.ExecuteAsync(async () =>
            {
                var state = await _evaluationStateService
                    .GetByConfigAndCorrelationKeyAsync(
                        config.Id,
                        correlationKey);

                if (state == null)
                {
                    state = new AlertEvaluationState
                    {
                        Id = Guid.NewGuid(),
                        AlertConfigId = config.Id,
                        CorrelationKey = correlationKey,
                        ConsecutiveFailures = 0,
                        ConsecutiveSuccesses = 0,
                        WindowStartedAt = eventTime.UtcDateTime,
                        LastEvaluatedAt = eventTime.UtcDateTime,
                        IsTriggered = false,
                        CreatedAt = DateTime.UtcNow,
                        ModifiedAt = DateTime.UtcNow
                    };

                    await _evaluationStateService
                        .CreateEvaluationStateAsync(state);
                }

                thresholdReached = _validator.EvaluateThreshold(
                    state,
                    config, monitoringEvent);

                await _evaluationStateService.UpdateEvaluationStateAsync(state);

            }, cancellationToken);

            return thresholdReached;
        }
    }
}
