using Monitoring.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Monitoring.Contracts.APIS
{
    public class MonitoringAlertApiClient : IMonitoringRequestAlertHandler
    {
        private readonly HttpClient _httpClient;

        public MonitoringAlertApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateHttpAlertAsync(
            HttpRequestMonitoringEvent monitoringEvent,
            CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/monitoring-alerts",
                monitoringEvent,
                cancellationToken);

            Console.WriteLine($"{response}");

            response.EnsureSuccessStatusCode();
        }

        public async Task ProcessHttpEventAsync(HttpRequestMonitoringEvent monitoringEvent, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/monitoring-alerts/process",
                monitoringEvent, 
                cancellationToken);


            Console.WriteLine($"{response}");

            response.EnsureSuccessStatusCode();

        }
    }
}
