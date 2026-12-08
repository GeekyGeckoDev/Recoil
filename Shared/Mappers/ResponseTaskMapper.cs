using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class ResponseTaskMapper
    {
        public static ResponseTaskDto ToDto(ResponseTask entity)
        {
            return new ResponseTaskDto
            {
                Id = entity.Id,
                IncidentId = entity.IncidentId,
                Title = entity.Title,
                Description = entity.Description,
                Priority = entity.Priority,
                Status = entity.Status,
                AssignedTo = entity.AssignedTo,
                AssignedBy = entity.AssignedBy,
                CreatedAt = entity.CreatedAt,
                DueAt = entity.DueAt,
                CompletedAt = entity.CompletedAt,
                Phase = entity.Phase,
                Notes = entity.Notes
            };
        }
    }
}
