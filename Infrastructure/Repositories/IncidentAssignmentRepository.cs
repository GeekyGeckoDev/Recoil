using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class IncidentAssignmentRepository : IInicidentAssignmentRepository
    {
        private readonly RecoilDbContext _context;

        public IncidentAssignmentRepository (RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateIncidentAssignmentAsync (IncidentAssignment assignment)
        {
            await _context.IncidentAssignments.AddAsync(assignment);

        }

        public async Task UpdateIncidentAssignmentAsync (IncidentAssignment assignment)
        {
            _context.IncidentAssignments.Update(assignment);

        }

        public async Task<List<IncidentAssignment>> GetAllAssignmentsAsync ()
        {
            return _context.IncidentAssignments.ToList();
        }

        public async Task<IncidentAssignment?> GetAssignmentFromIncidentAsync(Guid incidentId)
        {
            return await _context.Incidents
                .Where(i => i.Id == incidentId)
                .SelectMany(i => i.Assignments)
                .FirstOrDefaultAsync();
        }

    }
}
