
using Microsoft.AspNetCore.SignalR.Client;
using Monitoring.Contracts.Events;
using Monitoring.Domain.Entites;

namespace UI.Clients
{
    public class MonitoringHubClient : IAsyncDisposable
    {
        private readonly HubConnection _connection;

        public event Action<MonitoringEventRecord>? MonitoringEventReceived;

        public MonitoringHubClient(IConfiguration configuration)
        {
            var hubUrl = configuration["Monitoring:HubUrl"]
                ?? "https://localhost:7228/hubs/monitoring";  

            _connection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();

            _connection.On<MonitoringEventRecord>(
                "ReceiveMonitoringEvent",
                monitoringEvent =>
                {
                    MonitoringEventReceived?.Invoke(monitoringEvent);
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
