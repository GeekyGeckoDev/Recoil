using Application.IRepos;
using Monitoring.Application.Interfaces.Repositories;
using Monitoring.Application.IRepos;
using Monitoring.Application.IServices;
using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Application.Services
{
    public class MonitoringEventService : IMonitoringEventService
    {
        private readonly IMonitoringEventRepository _repository;

        private readonly IMIUnitOfWork _unitOfWork;

        public MonitoringEventService(IMonitoringEventRepository repository, IMIUnitOfWork unit)
        {
            _repository = repository;
            _unitOfWork = unit;
        }

        public async Task CreateMonitoringEventAsync(MonitoringEventRecord eventRecord)
        {
            await _repository.CreateMonitoringEventAsync(eventRecord);
        }

        public async Task AddRangeAsync (IEnumerable<MonitoringEventRecord> events,
            CancellationToken cancellationToken)
        {
            await _repository.AddRangeAsync(events, cancellationToken);
        }

        public async Task CreateAndAddRangeAsync(
      IEnumerable<MonitoringEventRecord> events,
      CancellationToken cancellationToken)
        {
            await AddRangeAsync(events, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
