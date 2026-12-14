using Monitoring.Contracts.Events;
using Monitoring.Domain.Entites;
using Monitoring.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Shared.Mappers
{
    public static class MonitoringEventRecordMapper
    {
        public static MonitoringEventRecord ToRecord(
            MonitoringEvent monitoringEvent,
            DataCaptureLevel captureLevel)
        {
            var payload = captureLevel switch
            {
                DataCaptureLevel.Sanitized =>
                    SanitizeEvent(monitoringEvent),

                DataCaptureLevel.Extended =>
                    CreateExtendedPayload(monitoringEvent),

                DataCaptureLevel.Full =>
                    CreateFullPayload(monitoringEvent),

                _ => throw new ArgumentOutOfRangeException(nameof(captureLevel))
            };
            return new MonitoringEventRecord
            {
                Id = Guid.NewGuid(),
                ExternalEventId = monitoringEvent.ExternalEventId,

                TraceId = monitoringEvent is HttpRequestMonitoringEvent httpRequest
         ? httpRequest.TraceId
         : null,

                SessionId = monitoringEvent is HttpRequestMonitoringEvent sessionEvent
         ? sessionEvent.SessionId
         : null,

                IpAddress = monitoringEvent is HttpRequestMonitoringEvent ipEvent
         ? ipEvent.IpAddress
         : null,

                EventType = monitoringEvent.GetType().Name,
                ReceivedAt = DateTimeOffset.UtcNow,

                ResponseStatus = monitoringEvent is HttpRequestMonitoringEvent httpEvent
         ? httpEvent.ResponseStatus
         : null,

                DurationMilliseconds = monitoringEvent is HttpRequestMonitoringEvent http
         ? http.DurationMilliseconds
         : null,

                Payload = JsonSerializer.Serialize(payload, payload.GetType())
            };
        }

        private static object SanitizeEvent(MonitoringEvent monitoringEvent)
        {
            if (monitoringEvent is not HttpRequestMonitoringEvent httpEvent)
                return new { httpEvent = monitoringEvent.EventId };

            return new
            {
                httpEvent.Method,
                httpEvent.Path,
                httpEvent.ResponseStatus,
                httpEvent.DurationMilliseconds,
                httpEvent.StartTime,
                httpEvent.EndTime
            };
        }

        private static object CreateExtendedPayload(MonitoringEvent monitoringEvent)
        {
            if (monitoringEvent is not HttpRequestMonitoringEvent httpEvent)
                return SanitizeEvent(monitoringEvent);

            return new
            {
                httpEvent.Method,
                httpEvent.Path,
                httpEvent.ResponseStatus,
                httpEvent.DurationMilliseconds,
                httpEvent.StartTime,
                httpEvent.EndTime,

                QueryString = SanitizeQueryString(httpEvent.QueryString),
                httpEvent.IpAddress,

                RequestHeaders = FilterHeaders(httpEvent.RequestHeaders),
                ResponseHeaders = FilterHeaders(httpEvent.ResponseHeaders)
            };
        }

        private static object CreateFullPayload(MonitoringEvent monitoringEvent)
        {
            if (monitoringEvent is not HttpRequestMonitoringEvent httpEvent)
                return CreateExtendedPayload(monitoringEvent);

            return new
            {
                httpEvent.Method,
                httpEvent.Path,
                httpEvent.ResponseStatus,
                httpEvent.DurationMilliseconds,
                httpEvent.StartTime,
                httpEvent.EndTime,

                QueryString = SanitizeQueryString(httpEvent.QueryString),
                httpEvent.IpAddress,

                RequestHeaders = FilterHeaders(httpEvent.RequestHeaders),
                ResponseHeaders = FilterHeaders(httpEvent.ResponseHeaders),

                httpEvent.RequestBody,
                httpEvent.ResponseBody
            };
        }

        private static Dictionary<string, string> FilterHeaders(
            Dictionary<string, string> headers)
        {
            string[] sensitiveHeaders =
            [
                "Authorization",
            "Cookie",
            "Set-Cookie",
            "Proxy-Authorization",
            "X-Api-Key"
            ];

            return headers
                .Where(header => !sensitiveHeaders.Contains(
                    header.Key,
                    StringComparer.OrdinalIgnoreCase))
                .ToDictionary(
                    header => header.Key,
                    header => header.Value);
        }

        private static string SanitizeQueryString(string queryString)
        {
            // Temporary conservative implementation:
            // don't persist query parameters until we have a proper filter.
            return string.IsNullOrWhiteSpace(queryString)
                ? string.Empty
                : "[Query string omitted]";
        }
    }
}
