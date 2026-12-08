using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class TimelineEventDto
    {
        public Guid Id { get; set; }

        public Guid IncidentId { get; set; }

        public IncidentEventType EventType { get; set; }

        public string Description { get; set; }

        public DateTimeOffset OccurredAt { get; set; }
        public DateTimeOffset RecordedAt { get; set; }

        public Guid? CreatedBy { get; set; }
    }
}
