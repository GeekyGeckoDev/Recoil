using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IPlaybookStepRepository
    {
        Task CreatePlaybookStepAsync(PlaybookStep step);

        Task UpdatePlaybookStepAsync(PlaybookStep step);
    }
}
