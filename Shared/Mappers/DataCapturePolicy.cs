using Monitoring.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class DataCapturePolicy
    {
        public static DataCaptureLevel GetCaptureLevel(MonitoringSeverity severity)
        {
            return severity switch
            {
                MonitoringSeverity.Normal => DataCaptureLevel.Sanitized,
                MonitoringSeverity.Warning => DataCaptureLevel.Extended,
                MonitoringSeverity.SecurityEvent => DataCaptureLevel.Full,

                _ => throw new ArgumentOutOfRangeException(nameof(severity))
            };
        }
    }
}
