using Domain.Enums;
using TaskStatus = Domain.Enums.TaskStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class ResponseTaskDto
    {
        public Guid Id { get; set; }

        public Guid IncidentId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public TaskPriority Priority { get; set; }

        public TaskStatus Status { get; set; }

        public Guid AssignedTo { get; set; }

        public Guid AssignedBy { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? DueAt { get; set; }

        public DateTimeOffset? CompletedAt { get; set; }

        public PlaybookPhase? Phase { get; set; }

        public string Notes { get; set; }
    }
}
