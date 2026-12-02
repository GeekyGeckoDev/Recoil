using Monitoring.Contracts.Events;
using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.IServices
{
        public interface IMonitoringNotifier
        {
            Task NotifyAsync(
                MonitoringEventRecord monitoringEvent,
                CancellationToken cancellationToken);

        }
    
}
