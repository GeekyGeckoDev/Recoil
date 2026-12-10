using Monitoring.Domain.Entites;
using System.Text.Json;

namespace Shared.Mappers
{
    public static class ApplicationLogRecordMapper
    {
        public static MonitoringEventRecord ToRecord(
            ApplicationLog applicationLog)
        {
            return new MonitoringEventRecord
            {
                EventType = nameof(ApplicationLog),
                OcurredAt = new DateTimeOffset(
                    applicationLog.Timestamp,
                    TimeSpan.Zero),
                ReceivedAt = DateTimeOffset.UtcNow,

                Payload = JsonSerializer.Serialize(applicationLog)
            };
        }
    }
}