using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.IServices
{
    public interface IIncidentAutomaticService
    {
        Task AddCorrelatedAlertAsync(
      Incident incident,
      Alert alert);

        Task HandleEventCorrelationAsync(Incident incident, IncidentMonitoringEvent monitoringEvent);
    }
}
