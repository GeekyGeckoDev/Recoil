using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class EvaluationStateService : IEvaluationStateService
    {
        private readonly IEvaluationStateRepository _evaluationStateRepository;

        public EvaluationStateService(IEvaluationStateRepository evaluationStateRepository)
        {
            _evaluationStateRepository = evaluationStateRepository;
        }

        public async Task CreateEvaluationStateAsync (AlertEvaluationState evaluationState)
        {
            await _evaluationStateRepository.CreateEvaluationStateAsync(evaluationState);
        }

        public async Task UpdateEvaluationStateAsync (AlertEvaluationState evaluationState)
        {
            await _evaluationStateRepository.UpdateEvaluationStateAsync(evaluationState);
        }

        public async Task<AlertEvaluationState?> GetEvaluationStateByIdAsync (Guid id)
        {
            return await _evaluationStateRepository.GetEvaluationStateByIdAsync(id);
        }

        public async Task<AlertEvaluationState?> GetByConfigAndCorrelationKeyAsync (Guid configId, string correlationKey)
        {
            return await _evaluationStateRepository.GetByConfigAndCorrelationKeyAsync(configId, correlationKey);
        }
    }
}
