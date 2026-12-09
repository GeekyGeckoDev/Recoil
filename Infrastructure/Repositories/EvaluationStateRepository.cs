using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class EvaluationStateRepository : IEvaluationStateRepository
    {
        private readonly RecoilDbContext _context;

        public EvaluationStateRepository (RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateEvaluationStateAsync (AlertEvaluationState evaluationState)
        {
            await _context.AlertEvaluationStates.AddAsync(evaluationState);
        }

        public async Task UpdateEvaluationStateAsync (AlertEvaluationState evaluationState)
        {
            _context.Update(evaluationState);
        }

        public async Task<AlertEvaluationState?> GetEvaluationStateByIdAsync (Guid id)
        {
            return await _context.AlertEvaluationStates.FindAsync(id);
        }

        public async Task<AlertEvaluationState> GetByConfigAndCorrelationKeyAsync(Guid configId, string correlationKey)
        {
            return await _context.AlertEvaluationStates
               .Where(aes => aes.AlertConfigId == configId && aes.CorrelationKey == correlationKey)
               .FirstAsync();

        }
    }
}
