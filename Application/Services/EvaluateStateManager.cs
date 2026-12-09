using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class EvaluateStateManager
    {

        private readonly IEvaluationStateService _evaluationStateService;

        private readonly IUnitOfWork _unitOfWork;

        public EvaluateStateManager (IEvaluationStateService evaluationStateService, IUnitOfWork unitOfWork)
        {
            _evaluationStateService = evaluationStateService;
            _unitOfWork = unitOfWork;
        }

        public async Task<AlertEvaluationState> GetOrCreateEvaluationStateAsync (Guid configId, string correlationKey, DateTime eventTime, CancellationToken cancellationToken)
        {
            var state = await _evaluationStateService.GetByConfigAndCorrelationKeyAsync(configId, correlationKey);

            if (state != null)
                return state;

            await _unitOfWork.ExecuteAsync(async () =>
            {

                state = new AlertEvaluationState
            {
                Id = Guid.NewGuid(),
                AlertConfigId = configId,
                CorrelationKey = correlationKey,
                ConsecutiveFailures = 0,
                ConsecutiveSuccesses = 0,
                WindowStartedAt = eventTime,
                LastEvaluatedAt = eventTime,
                IsTriggered = false,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            await _evaluationStateService.CreateEvaluationStateAsync(state);

          
            }, cancellationToken);

            return state;


        }
    }
}
