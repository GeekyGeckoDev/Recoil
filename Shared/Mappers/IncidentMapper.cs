using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class IncidentMapper
    {
        public static IncidentInfoDto ToInfoDto (Incident incident)
        {
            return new IncidentInfoDto
            {
                Id = incident.Id,
                Title = incident.Title,
                Description = incident.Description,
                CreatedAt = incident.CreatedAt,
                StartDateTime = incident.StartDateTime,
                EndDateTime = incident.StartDateTime,
                Status = incident.Status,
                Source = incident.Source,
                ModifiedAt = incident.ModifiedAt,
            
                DetectedAt = incident.DetectedAt,
                ContainedAt = incident.ContainedAt,
                EradicatedAt = incident.EradicatedAt,
                ResolvedAt = incident.ResolvedAt,


            };
        }

        public static IncidentTableviewDto ToTableViewDto (Incident incident)
        {

            return new IncidentTableviewDto
            {
                Id = incident.Id,
                Title = incident.Title,
                CreatedAt = incident.CreatedAt,
                StartDateTime = incident.StartDateTime,
                Status = incident.Status,
                Source = incident.Source
            };

        }
    }
}
