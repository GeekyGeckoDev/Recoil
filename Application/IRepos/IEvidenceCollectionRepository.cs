using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IEvidenceCollectionRepository
    {
        Task CreateEvidenceCollectionAsync(EvidenceCollection collection);

        Task UpdateEvidenceCollectionAsync(EvidenceCollection collection);
    }
}
