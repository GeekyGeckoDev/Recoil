using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ImpactChangeRepository : IImpactChangeRepository
    {
        private readonly RecoilDbContext _context;

        public ImpactChangeRepository(RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateImpactChangeAsync(IncidentImpactChange impactChange)
        {
            await _context.IncidentImpactChanges.AddAsync(impactChange);
        }
    }
}
