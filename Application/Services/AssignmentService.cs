using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IAssignmentRepository _assignmentRepository;

        public AssignmentService(IAssignmentRepository assignmentRepository)
        {
            _assignmentRepository = assignmentRepository;
        }

        public async Task CreateIncidentAssignmentAsync (IncidentAssignment assignment)
        {
            await _assignmentRepository.CreateAssignmentAsync(assignment);
        }

        public async Task UpdateIncidentAssignmentAsync (IncidentAssignment assignment)
        {
            await _assignmentRepository.UpdateAssignmentAsync(assignment);
        }

        public async Task<IncidentAssignment> GetAssignmentFromIncidentAsync (Guid incidentId)
        {
            return await _assignmentRepository.GetAssignmentByIncidentAsync(incidentId);
        }

        public async Task<List<IncidentAssignment>> GetAssignmentsByIncidentIdAsync(Guid incidentId)
        {
            return await _assignmentRepository.GetAssignmentsByIncidentIdAsync(incidentId);
        }

        public async Task<List<IncidentAssignment>> GetAllAssignmentsAsync ()
        {
            return await _assignmentRepository.GetAllAssignmentsAsync();
        }

        public async Task<List<IncidentAssignment>> GetAssignmentsByUserId(Guid userId)
        {
            return await _assignmentRepository.GetAssignmentsByUserId(userId);
        }
    }
}
