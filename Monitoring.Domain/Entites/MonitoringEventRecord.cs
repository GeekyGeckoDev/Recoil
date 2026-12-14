namespace Monitoring.Domain.Entites
{
    public class MonitoringEventRecord
    {
        public Guid Id { get; set; }
        public Guid ExternalEventId { get; set; }

        public string? TraceId { get; set; }
        public Guid? SessionId { get; set; }
        public string? IpAddress { get; set; }

        public string EventType { get; set; } = string.Empty;

        public DateTimeOffset OcurredAt { get; set; }
        public DateTimeOffset ReceivedAt { get; set; }

        // Display/filtering metadata
        public int? ResponseStatus { get; set; }
        public long? DurationMilliseconds { get; set; }

        public string Payload { get; set; } = string.Empty;
    }
}