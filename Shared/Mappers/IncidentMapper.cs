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
                EndDateTime = incident.EndDateTime,
                Status = incident.Status,
                Source = incident.Source,
                ModifiedAt = incident.ModifiedAt,
                Severity = incident.IncidentSeverity,
                Playbook = incident.Playbook != null
                ? PlaybookMapper.ToDto(incident.Playbook)
                : null,
                TimelineEvents = TimelineEventMapper.ToDtoList(incident.TimelineEvents),
                Assignments = AssignmentMapper.ToDtoList(incident.Assignments),
                ImpactChanges = ImpactChangeMapper.ToDtoList(incident.ImpactChanges),
                DetectedAt = incident.DetectedAt,
                ContainedAt = incident.ContainedAt,
                EradicatedAt = incident.EradicatedAt,
                ResolvedAt = incident.ResolvedAt,
                EvidenceCollections = EvidenceCollectionMapper.ToDtoList(incident.EvidenceCollections),
                Tasks = incident.Tasks != null ? incident.Tasks.ConvertAll(t => ResponseTaskMapper.ToDto(t)) : new List<ResponseTaskDto>(),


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

        public static Incident ToIncidentEntity (IncidentUpdateDto dto)
        {
            return new Incident
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                EndDateTime = dto.EndDateTime,
                Status = dto.Status,
                ContainedAt = dto.ContainedAt,
                EradicatedAt = dto.EradicatedAt,
                ResolvedAt = dto.ResolvedAt,
            };
        }
    }
}
