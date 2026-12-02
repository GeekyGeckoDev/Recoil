using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class IncidentUpdateAssignmentDto
    {
        public Guid alertId { get; set; }
        public Guid EmployeeId { get; set; }

    }

    public class AssignmentInfoDto
    {
        public Guid Id { get; set; }
        public Guid IncidentId { get; set; }
        public Guid EmployeeId { get; set; }

        public DateTime AssignedAt { get; set; }
        public Guid AssignedBy { get; set; }

        public DateTime? RemovedAt { get; set; }
        public Guid? RemovedBy { get; set; }

    }
}
