using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class PlaybookService : IPlaybookService
    {
        private readonly IPlaybookRepository _playbookRepository;

        public PlaybookService(IPlaybookRepository playbookRepository)
        {
            _playbookRepository = playbookRepository;
        }

        public async Task CreatePlaybookAsync (Playbook playbook)
        {
            await _playbookRepository.CreatePlaybookAsync(playbook);
        }

        public async Task UpdatePlaybookAsync (Playbook playbook)
        {
            await _playbookRepository.UpdatePlaybookAsync(playbook);
        }

        public async Task<Playbook> GetByCategoryAndSeverity (IncidentCategory category, Severity severity)
        {
            return await _playbookRepository.GetByCategoryAndSeverity(category, severity);
        }
    }
}
