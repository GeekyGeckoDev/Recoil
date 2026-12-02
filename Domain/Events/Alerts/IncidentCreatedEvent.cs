using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Events.Alerts
{
    public class IncidentCreatedEvent : IDomainEvent
    {
        public Incident Incident { get; set; }

        public DateTime OccurredOn { get; }

        public IncidentCreatedEvent(Incident incident)
        {
            Incident = incident;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
