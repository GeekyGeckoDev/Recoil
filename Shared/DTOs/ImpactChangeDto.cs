using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class ImpactChangeDto
    {
        public Guid Id { get; set; }

        public Guid IncidentId { get; set; }

        public Guid ModifiedBy { get; set; }

        public ServiceStatus PreviousImpact { get; set; }

        public ServiceStatus NewImpact { get; set; }

        public ServiceStatus Impact { get; set; }
        public DateTime ModifiedAt { get; set; }

    }

    public class ImpactChangeCreateDto
    {
        public Guid IncidentId { get; set; }
        public ServiceStatus NewImpact { get; set; }

    }

  
}
