using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class IncidentMonitoringEvent
    {
        public Guid Id { get; set; }

        public Guid IncidentId { get; set; }

        public string Method { get; set; } = string.Empty;

        public Guid MonitoringEventRecordId { get; set; }

        public int ResponseStatus { get; set; }

        public string? TraceId { get; set; }
        public Guid? SessionId { get; set; }
        public string? IpAddress { get; set; }


        public DateTimeOffset CorrelatedAt { get; set; }

        public Incident Incident { get; set; } = null!;
    }
}
