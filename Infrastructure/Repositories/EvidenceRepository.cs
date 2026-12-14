using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class EvidenceRepository : IEvidenceRepository
    {
        private readonly RecoilDbContext _context;

        public EvidenceRepository(RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateEvidenceAsync(Evidence evidence)
        {
            await _context.Evidence.AddAsync(evidence);
        }

        public async Task UpdateEvidenceAsync(Evidence evidence)
        {
            _context.Evidence.Update(evidence);
        }
    }
}
