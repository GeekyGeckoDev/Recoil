using Microsoft.Extensions.Logging;
using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.SDK.Extensions
{
    public class RecoilLoggerProvider : ILoggerProvider
    {
        private readonly Action<ApplicationLog> _onLogCaptured;

        public RecoilLoggerProvider(
            Action<ApplicationLog> onLogCaptured)
        {
            _onLogCaptured = onLogCaptured;
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new RecoilLogger(
                categoryName,
                _onLogCaptured);
        }

        public void Dispose()
        {
        }
    }
}
