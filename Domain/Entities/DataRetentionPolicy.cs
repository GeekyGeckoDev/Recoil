using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class DataRetentionPolicy
    {
        public int MonitoringEventsDays { get; set; }
        public int ExtendedMonitoringEventsDays { get; set; }
        public int FullMonitoringEventsDays { get; set; }
        public int WebhookLogsDays { get; set; }
    }
}
