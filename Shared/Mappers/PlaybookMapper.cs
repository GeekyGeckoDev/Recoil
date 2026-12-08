using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class PlaybookMapper
    {
        public static PlaybookInfoDto ToDto(Playbook entity)
        {
            return new PlaybookInfoDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                Category = entity.Category,
                MinimumSeverity = entity.MinimumSeverity,
                Steps = entity.Steps.Select(ToStepDto).ToList(),
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                ModifiedAt = entity.ModifiedAt,
                CreatedBy = entity.CreatedBy,
                ModifiedBy = entity.ModifiedBy
            };
        }

        public static PlaybookStepDto ToStepDto(PlaybookStep entity)
        {
            return new PlaybookStepDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                StepOrder = entity.Order,
                IsRequired = entity.IsRequired,
                Phase = entity.Phase,
                CheckListItems = entity.ChecklistItems
            };
        }
    }
}
