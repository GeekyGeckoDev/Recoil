using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class AssignmentUpdateDto
    {
        public Guid alertId { get; set; }
        public Guid EmployeeId { get; set; }

    }

    public class AssignmentInfoDto
    {
        public Guid Id { get; set; }
        public Guid IncidentId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime AssignedAt { get; set; }
        public Guid AssignedBy { get; set; }
        public string AssignedByName { get; set; } = string.Empty;
        public DateTime? RemovedAt { get; set; }
        public Guid? RemovedBy { get; set; }

    }
}
