using APIMonitoring.Hubs;
using Microsoft.AspNetCore.SignalR;
using Monitoring.Application.IServices;
using Monitoring.Contracts.Events;
using Monitoring.Domain.Entites;

namespace Monitoring.Application.Services
{
    public class SignalRMonitoringNotifier : IMonitoringNotifier
    {
        private readonly IHubContext<MonitoringHub> _hubContext;

        public SignalRMonitoringNotifier(IHubContext<MonitoringHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyAsync(
    MonitoringEventRecord monitoringEvent,
    CancellationToken cancellationToken)
        {
            try
            {
                await _hubContext.Clients
                    .Group(MonitoringHub.DashboardGroup)
                    .SendAsync(
                        "ReceiveMonitoringEvent",
                        monitoringEvent,
                        cancellationToken);
            }
            catch (Exception ex)
            {
              
                throw;
            }
        }

     
    }
}
