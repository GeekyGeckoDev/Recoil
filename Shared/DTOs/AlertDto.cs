using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class AlertDto
    {
        public DateTimeOffset? AcknowledgedAt { get; set; }
        public Guid? AcknowledgedBy { get; set; }
    }
}
