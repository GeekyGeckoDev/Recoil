using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class PlaybookStepService : IPlaybookStepService
    {
        private readonly IPlaybookStepRepository _repository;

        public PlaybookStepService (IPlaybookStepRepository repository)
        {
            _repository = repository;
        }

        public async Task CreatePlaybookStepAsync (PlaybookStep step)
        {
            await _repository.CreatePlaybookStepAsync(step);
        }

        public async Task UpdatePlaybookStepAsync (PlaybookStep step)
        {
            await _repository.UpdatePlaybookStepAsync(step);
        }


    }
}
