using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class IncidentInfoDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }

        public IncidentStatus Status { get; set; }

        public string Source { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public List<AssignmentInfoDto> Assignments { get; set; }

        public DateTime? DetectedAt { get; set; }
        public DateTime? ContainedAt { get; set; }
        public DateTime? EradicatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }



    }

    public class IncidentTableviewDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }
        public DateTime StartDateTime { get; set; }

        public IncidentStatus Status { get; set; }

        public string Source { get; set; }

    }
}
