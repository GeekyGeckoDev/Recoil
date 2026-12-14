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

        public async Task<Guid> GetOrCreateEvaluationStateAsync(
      AlertConfig config,
      string correlationKey,
      DateTimeOffset eventTime,
      HttpRequestMonitoringEvent monitoringEvent,
      CancellationToken cancellationToken)
        {
            Guid stateId = Guid.Empty;
            bool thresholdReached = false;

            await _unitOfWork.ExecuteAsync(async () =>
            {
                var state = await _evaluationStateService
                    .GetByConfigAndCorrelationKeyAsync(config.Id, correlationKey);

                if (state == null)
                {
                    state = new AlertEvaluationState
                    {
                        Id = Guid.NewGuid(),
                        AlertConfigId = config.Id,
                        CorrelationKey = correlationKey,
                        ConsecutiveFailures = 5,
                        ConsecutiveSuccesses = 3,
                        WindowStartedAt = eventTime.UtcDateTime,
                        LastEvaluatedAt = eventTime.UtcDateTime,
                        IsTriggered = false,
                        CreatedAt = DateTime.UtcNow,
                        ModifiedAt = DateTime.UtcNow
                    };

                    await _evaluationStateService.CreateEvaluationStateAsync(state);
                }

                if (state != null)
                {

                    await _evaluationStateService.UpdateEvaluationStateAsync(state);

                }

                thresholdReached = _validator.EvaluateThreshold(
                  state,
                  config, monitoringEvent);

                stateId = state.Id;

            }, cancellationToken);

            return stateId;
        }
    }
}
