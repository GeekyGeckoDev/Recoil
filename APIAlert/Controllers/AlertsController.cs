using Application.IServices;
using Microsoft.AspNetCore.Mvc;
using Monitoring.Contracts.Events;
using Shared.DTOs.Requests;

namespace APIAlert.Controllers
{
    [ApiController]
    [Route("api/monitoring-alerts")]
    public class MonitoringAlertsController : ControllerBase
    {
        private readonly IMonitoringAlertHandler _alertHandler;

        public MonitoringAlertsController(
            IMonitoringAlertHandler alertHandler)
        {
            _alertHandler = alertHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateHttpAlert(
            [FromBody] HttpRequestMonitoringEvent monitoringEvent,
            CancellationToken cancellationToken)
        {
            await _alertHandler.CreateHttpAlertAsync(
                monitoringEvent,
                cancellationToken);

            return Ok();
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessHttpEventAsync(
     [FromBody] HttpRequestMonitoringEvent monitoringEvent,
     CancellationToken cancellationToken)
        {
            await _alertHandler.ProcessHttpEventAsync(
                monitoringEvent, cancellationToken);

            return Ok();
        }
    }

}
