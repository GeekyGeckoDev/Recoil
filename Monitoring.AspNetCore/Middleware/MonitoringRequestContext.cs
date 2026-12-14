using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.AspNetCore.Middleware
{
    public static class MonitoringRequestContext
    {
        public static readonly object ExternalEventIdKey = new();

        public static Guid? GetExternalEventId(HttpContext? context)
        {
            if (context?.Items.TryGetValue(
                ExternalEventIdKey, out var value) == true
                && value is Guid externalEventId)
            {
                return externalEventId;
            }

            return null;
        }

      
    }
}
