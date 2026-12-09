using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class IncidentImpactChange
    {
        public Guid Id { get; set; }

        public Guid IncidentId { get; set; }

        public Guid ChangedBy { get; set; }
        public ServiceStatus PreviousImpact { get; set; }
        public ServiceStatus NewImpact { get; set; }

        public ServiceStatus Impact { get; set; }

        public DateTime ModifiedAt { get; set; }

        public Guid ModifiedBy { get; set; }

        public Incident Incident { get; set; }

        public IncidentImpactChange()
        {
            Id = new Guid();
        }
    }
}
