using Domain.Auditing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AlertEvaluationState : IAuditable
    {
        public Guid Id { get; set; }

        public Guid AlertConfigId { get; set; }
        public AlertConfig AlertConfig { get; set; }

        // Identifies the target being evaluated.
        public string CorrelationKey { get; set; } = string.Empty;

        public int ConsecutiveFailures { get; set; }
        public int ConsecutiveSuccesses { get; set; }

        public DateTimeOffset WindowStartedAt { get; set; }
        public DateTimeOffset LastEvaluatedAt { get; set; }

        public bool IsTriggered { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public ICollection<Alert> Alerts { get; set; } = [];
    }
}
