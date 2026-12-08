using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class EvidenceCollectionDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public Guid IncidentId { get; set; }

        public List<EvidenceItemDto> EvidenceItems { get; set; } = [];
    }
}
