using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IEvaluationStateService
    {
        Task CreateEvaluationStateAsync(AlertEvaluationState evaluationState);

        Task UpdateEvaluationStateAsync(AlertEvaluationState evaluationState);

        Task<AlertEvaluationState?> GetEvaluationStateByIdAsync(Guid id);

        Task<AlertEvaluationState> GetByConfigAndCorrelationKeyAsync(Guid configId, string correlationKey);
    }
}
