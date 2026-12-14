using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface ICorrelationService
    {
        Task<Incident?> CorrelateAlertsToIncident(string traceId);
    }
}
