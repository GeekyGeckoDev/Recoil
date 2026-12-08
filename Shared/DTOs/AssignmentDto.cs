using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class IncidentAssignmentDto
    {
        public Guid IncidentId { get; set; }

        public string IncidentTitle { get; set; }

        public IncidentStatus IncidentStatus { get; set; }

        public DateTime AssignedAt { get; set; }

        public string AssignedBy { get; set; }

    }

    public class AssignmentDto
    {
        public Guid Id { get; set; }
        public Guid IncidentId { get; set; }
        public string IncidentTitle { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime AssignedAt { get; set; }
        public string AssignedBy { get; set; }
    }
}
