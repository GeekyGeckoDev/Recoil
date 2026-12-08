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

        public IncidentImpact PreviousImpact { get; set; }

        public IncidentImpact NewImpact { get; set; }

        public IncidentImpact Impact { get; set; }
        public DateTime ModifiedAt { get; set; }

    }
}
