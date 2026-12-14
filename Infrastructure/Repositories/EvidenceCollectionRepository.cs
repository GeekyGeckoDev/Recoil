using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class EvidenceCollectionRepository : IEvidenceCollectionRepository
    {
        private readonly RecoilDbContext _context;

        public EvidenceCollectionRepository(RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateEvidenceCollectionAsync (EvidenceCollection collection)
        {
            await _context.EvidenceCollections.AddAsync(collection);
        }

        public async Task UpdateEvidenceCollectionAsync (EvidenceCollection collection)
        {
            _context.EvidenceCollections.Update(collection);
        }
    }
}
