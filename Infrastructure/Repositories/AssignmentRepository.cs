using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly RecoilDbContext _context;

        public AssignmentRepository (RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateAssignmentAsync (IncidentAssignment assignment)
        {
            await _context.IncidentAssignments.AddAsync(assignment);

        }

        public async Task UpdateAssignmentAsync (IncidentAssignment assignment)
        {
            _context.IncidentAssignments.Update(assignment);

        }

        public async Task<List<IncidentAssignment>> GetAllAssignmentsAsync ()
        {
            return _context.IncidentAssignments.ToList();
        }

        public async Task<IncidentAssignment?> GetAssignmentByIncidentAsync(Guid incidentId)
        {
            return await _context.Incidents
                .Where(i => i.Id == incidentId)
                .SelectMany(i => i.Assignments)
                .FirstOrDefaultAsync();
        }

        public async Task<List<IncidentAssignment>> GetAssignmentsByIncidentIdAsync(Guid incidentId)
        {
            return await _context.IncidentAssignments
                .Where(a => a.IncidentId == incidentId)
                .ToListAsync();
        }

        public async Task<List<IncidentAssignment>> GetAssignmentsByUserId (Guid userId)
        {
            return await _context.IncidentAssignments
                .Where(a => a.AssignedBy == userId)
                .ToListAsync();
        }

    }
}
