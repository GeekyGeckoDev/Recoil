using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class PlaybookStepRepository : IPlaybookStepRepository
    {
        private readonly RecoilDbContext _context;

        public PlaybookStepRepository (RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreatePlaybookStepAsync (PlaybookStep step)
        {
            await _context.PlaybookSteps.AddAsync(step);
        }

        public async Task UpdatePlaybookStepAsync (PlaybookStep step)
        {
            _context.PlaybookSteps.Update(step);
        }

   
    }
}
