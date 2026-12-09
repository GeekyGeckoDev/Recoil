using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum CorrelationStrategy
    {
        Global,
        SourceIp,
        UserIdentifier,
        SourceIpAndUserIdentifier,
        Service
    }
}
