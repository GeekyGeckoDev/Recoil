using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class IncidentMonitoringEventRepository
    {
        private readonly RecoilDbContext _context;

        public IncidentMonitoringEventRepository(RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateMonitoringEventAsync (IncidentMonitoringEvent monitoringEvent)
        {
            await _context.IncidentMonitoringEvents.AddAsync(monitoringEvent);
        }

        public async Task UpdateMonitoringEventAsync (IncidentMonitoringEvent monitoringEvent)
        {
            _context.IncidentMonitoringEvents.Update(monitoringEvent);
        }


    }
}
