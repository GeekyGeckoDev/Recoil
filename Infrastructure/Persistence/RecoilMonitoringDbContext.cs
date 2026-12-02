
using Microsoft.EntityFrameworkCore;
using Monitoring.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    //Making a seperate database keeps the core database from being flooded.
    public class RecoilMonitoringDbContext : DbContext
    {
        public RecoilMonitoringDbContext(DbContextOptions<RecoilMonitoringDbContext> options)
            : base(options)
        {

        }

        public virtual DbSet<MonitoringEventRecord> MonitoringEventRecords { get; set; }
    }
}
