using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class TimelineEventMapper
    {
        public static TimelineEventDto ToDto(IncidentTimelineEvent entity)
        {
            return new TimelineEventDto
            {
                Id = entity.Id,
                IncidentId = entity.IncidentId,
                EventType = entity.EventType,
                Description = entity.Description,
                OccurredAt = entity.OccurredAt,
                RecordedAt = entity.RecordedAt,
                CreatedBy = entity.CreatedBy,
            };
        }

        public static List<TimelineEventDto> ToDtoList(ICollection<IncidentTimelineEvent> entities)
        {
            List<TimelineEventDto> dtos = new List<TimelineEventDto>();
            foreach (var entity in entities)
            {
                dtos.Add(ToDto(entity));
            }
            return dtos;
        }
    }
}
