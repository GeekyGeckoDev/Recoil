using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class AlertRepository : IAlertRepository
    {
        private readonly RecoilDbContext _context;


        public AlertRepository(RecoilDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> CreateAlertAsync(Alert alert)
        {
            await _context.Alerts.AddAsync(alert);
            return alert.Id;


        }

        public async Task UpdateAlertAsync(Alert alert)
        {
            _context.Alerts.Update(alert);

        }

        public async Task<Alert> GetAlertByIdAsync(Guid id)
        {
            return await _context.Alerts.FindAsync(id);

        }

        public async Task<List<Alert>> GetAllAlertsAsync ()
        {
            return _context.Alerts.ToList();
        }

        public async Task<List<Alert>> GetByTraceSessionIP(
      string? traceId,
      Guid? sessionId,
      string? ip)
        {
            return  _context.Alerts
                .Where(a =>
                    (traceId != null && a.TraceId == traceId ? 1 : 0) +
                    (sessionId != null && a.SessionId == sessionId ? 1 : 0) +
                    (ip != null && a.IpAddress == ip ? 1 : 0) >= 2)
                .ToList();
        }
    }
}
