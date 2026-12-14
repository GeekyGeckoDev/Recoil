using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IEvaluationStateRepository
    {
        Task CreateEvaluationStateAsync(AlertEvaluationState evaluationState);

        Task UpdateEvaluationStateAsync(AlertEvaluationState evaluationState);

        Task<AlertEvaluationState?> GetEvaluationStateByIdAsync(Guid id);

        Task<AlertEvaluationState?> GetByConfigAndCorrelationKeyAsync(Guid configId, string correlationKey);
    }
}
