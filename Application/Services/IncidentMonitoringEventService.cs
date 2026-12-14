using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IncidentMonitoringEventService : IIncidentMonitoringEventService
    {
        private readonly IIncidentMonitoringEventRepository _eventRepository;

        public async Task CreateMonitoringEventAsync (IncidentMonitoringEvent monitoringEvent)
        {
            await _eventRepository.CreateMonitoringEventAsync(monitoringEvent);
        }
    }
}
