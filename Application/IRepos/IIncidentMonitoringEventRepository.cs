using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IIncidentMonitoringEventRepository
    {
        Task CreateMonitoringEventAsync(IncidentMonitoringEvent monitoringEvent);

        Task UpdateMonitoringEventAsync(IncidentMonitoringEvent monitoringEvent);

    }
}
