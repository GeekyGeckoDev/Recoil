using Microsoft.Extensions.Logging;
using Monitoring.Domain.Entites;
using Monitoring.SDK.Extensions;
using Shared.Mappers;

var capturedLogs = new List<ApplicationLog>();

using var provider = new RecoilLoggerProvider(
    capturedLogs.Add);

using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddProvider(provider);
});

var logger = loggerFactory.CreateLogger("Demo.PaymentService");

logger.LogWarning(
    new EventId(1001, "PaymentWarning"),
    "Payment processing took longer than expected.");

foreach (var applicationLog in capturedLogs)
{
    var record = ApplicationLogRecordMapper.ToRecord(applicationLog);

    Console.WriteLine(record.Payload);
}