
using Microsoft.AspNetCore.SignalR.Client;

using Monitoring.Contracts.Events;
using Monitoring.Domain.Entites;


namespace UI.Clients
{
    public class AlertHubClient : IAsyncDisposable
    {
        private readonly HubConnection _connection;
        public event Action<HttpRequestMonitoringEvent, Guid>? MonitoringAlertReceived;

        public AlertHubClient(IConfiguration configuration)
        {
            var alertUrl = configuration["Alerting:AlertUrl"]
                ?? "https://localhost:7108/hubs/alerting";

            _connection = new HubConnectionBuilder()
                .WithUrl(alertUrl)
                .WithAutomaticReconnect()
                .Build();


            _connection.On<HttpRequestMonitoringEvent, Guid>(
            "ReceivedNewAlert",
            (monitoringEvent, alertId) =>
            {
                MonitoringAlertReceived?.Invoke(monitoringEvent, alertId);
            });

            _connection.Closed += exception =>
            {
                return Task.CompletedTask;
            };

            _connection.Reconnecting += exception =>
            {
                return Task.CompletedTask;
            };

            _connection.Reconnected += connectionId =>
            {
                return Task.CompletedTask;
            };
        }

        public async Task StartAsync()
        {
            if (_connection.State == HubConnectionState.Disconnected)
            {

                await _connection.StartAsync();

            }
        }

        public async Task StopAsync()
        {
            if (_connection.State != HubConnectionState.Disconnected)
            {
                await _connection.StopAsync();
            }
        }

        public async ValueTask DisposeAsync()
        {
            await _connection.DisposeAsync();
        }
    }
}
