using APIAlert.Hubs;
using Application.IServices;
using Microsoft.AspNetCore.SignalR;
using Monitoring.Contracts.Events;

namespace APIAlert.Extensions
{
    public class SignalRMonitoringAlert : ISignalRMonitoringAlert
    {
        private readonly IHubContext<AlertMonitoringHub> _hubContext;

        public SignalRMonitoringAlert(IHubContext<AlertMonitoringHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyAlertAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken, Guid alertId)
        {
            try
            {

                await _hubContext.Clients
                    .Group(AlertMonitoringHub.DashboardGroup)
                    .SendAsync(
                        "ReceivedNewAlert",
                        monitoringEvent, alertId,
                        cancellationToken);


            }
            catch (Exception ex)
            {

                throw;
            }

        }

    }
}
