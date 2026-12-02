using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.Analysis
{
    public static class MonitoringEventCorrelationAnalyzer
    {
        public static Dictionary<Guid, List<MonitoringEventRecord>>
            GroupByExternalEventId(
                IEnumerable<MonitoringEventRecord> records)
        {
            return records
                .GroupBy(record => record.ExternalEventId)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToList());
        }
    }
}
