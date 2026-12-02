using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Monitoring.Application.Interfaces.Repositories;
using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recoil.Infrastructure.Repositories.Monitoring
{
    public class MonitoringEventRepository : IMonitoringEventRepository
    {
        private readonly RecoilMonitoringDbContext _context;

        public MonitoringEventRepository(RecoilMonitoringDbContext context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(
            IEnumerable<MonitoringEventRecord> events,
            CancellationToken cancellationToken)
        {
            await _context.MonitoringEventRecords.AddRangeAsync(
                events,
                cancellationToken);
        }

        public async Task CreateMonitoringEventAsync (MonitoringEventRecord eventRecord)
        {
            await _context.MonitoringEventRecords.AddAsync(eventRecord);
        }
    }
}
