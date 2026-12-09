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
                Impact = incident.Impact,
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

        public static void UpdateIncidentEntity(Incident incident, IncidentUpdateDto dto)
        {
            incident.Title = dto.Title;
            incident.Description = dto.Description;
            incident.EndDateTime = dto.EndDateTime;
            incident.Status = dto.Status;
            incident.ContainedAt = dto.ContainedAt;
            incident.EradicatedAt = dto.EradicatedAt;
            incident.ResolvedAt = dto.ResolvedAt;
        }
    }
}
