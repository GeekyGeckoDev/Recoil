using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IncidentAssignmentService : IIncidentAssignmentService
    {
        private readonly IInicidentAssignmentRepository _assignmentRepository;

        public IncidentAssignmentService(IInicidentAssignmentRepository assignmentRepository)
        {
            _assignmentRepository = assignmentRepository;
        }

        public async Task CreateIncidentAssignmentAsync (IncidentAssignment assignment)
        {
            await _assignmentRepository.CreateIncidentAssignmentAsync(assignment);
        }

        public async Task UpdateIncidentAssignmentAsync (IncidentAssignment assignment)
        {
            await _assignmentRepository.UpdateIncidentAssignmentAsync(assignment);
        }

        public async Task<IncidentAssignment> GetAssignmentFromIncidentAsync (Guid incidentId)
        {
            return await _assignmentRepository.GetAssignmentFromIncidentAsync(incidentId);
        }

        public async Task<List<IncidentAssignment>> GetAllAssignmentsAsync ()
        {
            return await _assignmentRepository.GetAllAssignmentsAsync();
        }
    }
}
