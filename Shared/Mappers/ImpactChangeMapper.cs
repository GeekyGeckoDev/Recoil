using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class ImpactChangeMapper
    {
        public static ImpactChangeDto ToDto(IncidentImpactChange entity)
        {
            return new ImpactChangeDto
            {
                Id = entity.Id,
                IncidentId = entity.IncidentId,
                ModifiedBy = entity.ModifiedBy,
                PreviousImpact = entity.PreviousImpact,
                NewImpact = entity.NewImpact,
                Impact = entity.Impact,
                ModifiedAt = entity.ModifiedAt

            };
        }

        public static List<ImpactChangeDto> ToDtoList(ICollection<IncidentImpactChange> entities)
        {
            List<ImpactChangeDto> dtos = new List<ImpactChangeDto>();
            foreach (var entity in entities)
            {
                dtos.Add(ToDto(entity));
            }
            return dtos;
        }

        public static IncidentImpactChange ToEntity(ImpactChangeCreateDto dto)
        {
            return new IncidentImpactChange
            {
                IncidentId = dto.IncidentId,
                NewImpact = dto.NewImpact,
                Impact = dto.NewImpact, // Assuming the new impact is the current impact
                ModifiedAt = DateTime.UtcNow
            };
        }
    }
}
