using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;
using Monitoring.Domain.Entites;

namespace Monitoring.SDK.Extensions
{
    public class RecoilLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly Action<ApplicationLog> _onLogCaptured;

        public RecoilLogger(
            string categoryName,
            Action<ApplicationLog> onLogCaptured)
        {
            _categoryName = categoryName;
            _onLogCaptured = onLogCaptured;
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var message = formatter(state, exception);

            var applicationLog = new ApplicationLog
            {
                ExternalEventId = Guid.NewGuid(),
                Message = message,
                Timestamp = DateTime.UtcNow,
                CallingSource = _categoryName,
                LogLevel = logLevel.ToString(),
                SourceEventId = eventId.Id
            };

            _onLogCaptured(applicationLog);
        }
    }
}
