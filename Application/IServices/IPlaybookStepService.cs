using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IPlaybookStepService
    {
        Task CreatePlaybookStepAsync(PlaybookStep step);

        Task UpdatePlaybookStepAsync(PlaybookStep step);
    }
}
