using APIMonitoring.Extensions;
using Microsoft.AspNetCore.Mvc;
using Monitoring.Application.Analysis;
using Monitoring.Application.IServices;
using Monitoring.Contracts.Events;
using Monitoring.Domain.Entites;
using Shared.Mappers;

namespace Monitoring.API.Controllers
{
    [ApiController]
    [Route("api/monitoring/events")]
    public class MonitoringEventsController : ControllerBase
    {
        private readonly IMonitoringNotifier _monitoringNotifier;
        private readonly IMonitoringEventService _monitoringEventService;

        private readonly IMonitoringSeverityEvaluator _evaluator;



        public MonitoringEventsController(
            IMonitoringNotifier monitoringNotifier,
            IMonitoringEventService monitoringEventService, IMonitoringSeverityEvaluator evaluator)
        {
            _monitoringNotifier = monitoringNotifier;
            _monitoringEventService = monitoringEventService;
            _evaluator = evaluator;

        }

        [HttpPost("batch")]
        public async Task<IActionResult> ReceiveBatch(
    [FromBody] List<MonitoringEvent> events,
    CancellationToken cancellationToken)
        {
            var records = new List<MonitoringEventRecord>();

            foreach (var monitoringEvent in events)
            {
                if (monitoringEvent is HttpRequestMonitoringEvent httpEvent)
                {
                    var severity = await _evaluator.EvaluateSeverityAsync(
                        httpEvent,
                        cancellationToken);

                    var captureLevel = DataCapturePolicy.GetCaptureLevel(severity);

                    var record = MonitoringEventRecordMapper.ToRecord(
                        httpEvent,
                        captureLevel);

                    records.Add(record);

                    await _monitoringEventService.CreateAndAddRangeAsync(
                        new List<MonitoringEventRecord> { record },
                        cancellationToken);

                    await _monitoringNotifier.NotifyAsync(
                        record,
                        cancellationToken);
                }
            }

            var correlatedEvents =
                MonitoringEventCorrelationAnalyzer.GroupByExternalEventId(records);

            return Ok(new
            {
                Received = events.Count,
                CorrelatedGroups = correlatedEvents.Count
            });
        }
    }
}
