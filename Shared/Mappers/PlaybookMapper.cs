using Domain.Entities;
using Domain.Events;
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

        public static Playbook ToNewEntity (PlaybookCreateDto dto)
        {
            return new Playbook
            { 
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.IncidentCategory,
                MinimumSeverity = dto.MinimumSeverity,
                Steps = ToList(dto.Steps),
                IsActive = dto.isActive
            };

        }

        public static void UpdateEntity (Playbook entity, PlaybookUpdateDto dto)
        {
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Category = dto.IncidentCategory;
            entity.MinimumSeverity = dto.MinimumSeverity;
            entity.Steps = (ICollection<PlaybookStep>)dto.Steps;
            entity.IsActive = dto.isActive;


            

        }

        public static PlaybookStep ToNewStepEntity(PlaybookStepCreateDto dto)
        {
            return new PlaybookStep
            {
                Title = dto.Title,
                Description = dto.Description,
                Order = dto.Order,
                IsRequired = dto.IsRequired,
                Phase = dto.Phase,
                ChecklistItems = dto.ChecklistItems
            };

        }

        public static List<PlaybookStep> ToList(ICollection<PlaybookStepCreateDto> entities)
        {
            List<PlaybookStep> steps = new List<PlaybookStep>();

            foreach (var entity in entities)
            {
                steps.Add(ToNewStepEntity(entity));
            }

            return steps;
        }

        public static void UpdateStepEntity(PlaybookStep entity, PlaybookStepUpdateDto dto)
        {
            entity.Order = dto.Order;
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Phase = dto.Phase;
            entity.IsRequired = dto.IsRequired;
            entity.ChecklistItems = dto.ChecklistItems;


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
