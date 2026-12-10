using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IPlaybookRepository
    {
        Task CreatePlaybookAsync(Playbook playbook);

        Task UpdatePlaybookAsync(Playbook playbook);

        Task<Playbook> GetByCategoryAndSeverity(IncidentCategory category, Severity severity);

    }
}
