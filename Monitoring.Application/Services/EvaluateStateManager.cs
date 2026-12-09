using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.Services
{
    public class EvaluateStateManager
    {

        public async Task<AlertEvaluationState> GetOrCreateEvaluationStateAsync (Guid configId, string correlationKey, DateTime eventTime)
        {
            var state = await 
        }
    }
}
