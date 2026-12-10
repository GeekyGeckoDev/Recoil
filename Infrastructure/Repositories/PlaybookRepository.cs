using Application.IRepos;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class PlaybookRepository : IPlaybookRepository
    {
        private readonly RecoilDbContext _context;

        public PlaybookRepository (RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreatePlaybookAsync (Playbook playbook)
        {
            await _context.Playbooks.AddAsync(playbook);
        }

        public async Task UpdatePlaybookAsync (Playbook playbook)
        {
            _context.Playbooks.Update(playbook);
        }

        public async Task<Playbook> GetByCategoryAndSeverity (IncidentCategory category, Severity severity)
        {
            return await _context.Playbooks
                .Where(pb => pb.Category == category)
                .Where(pb => pb.MinimumSeverity == severity)
                .Include(pb => pb.Steps)
                .FirstAsync();
        }
    }
}
