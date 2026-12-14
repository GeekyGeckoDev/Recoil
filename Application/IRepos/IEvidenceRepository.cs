using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IEvidenceRepository
    {
        Task CreateEvidenceAsync(Evidence evidence);

        Task UpdateEvidenceAsync(Evidence evidence);
    }
}
