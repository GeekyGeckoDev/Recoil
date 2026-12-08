using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class EvidenceCollectionMapper
    {
        public static EvidenceCollectionDto ToDto(EvidenceCollection entity)
        {
            return new EvidenceCollectionDto
            {
                Id = entity.Id,
                IncidentId = entity.IncidentId,
                Name = entity.Name,
                Description = entity.Description,
                EvidenceItems = entity.Evidence != null ? entity.Evidence.ConvertAll(e => ToItemDto(e)) : new List<EvidenceItemDto>(),

            };
        }

        public static List<EvidenceCollectionDto> ToDtoList(ICollection<EvidenceCollection> entities)
        {
            List<EvidenceCollectionDto> dtos = new List<EvidenceCollectionDto>();
            foreach (var entity in entities)
            {
                dtos.Add(ToDto(entity));
            }
            return dtos;
        }

        public static EvidenceItemDto ToItemDto(Evidence entity)
        {
            return new EvidenceItemDto
            {
                Id = entity.Id,
                DisplayName = entity.DisplayName,
                FileName = entity.FileName,
                Description = entity.Description,
                Type = entity.Type,
                FilePath = entity.FilePath,
                FileSize = entity.FileSize,
                CollectedAt = entity.CollectedAt,
                CollectedBy = entity.CollectedBy,
                CollectionMethod = entity.CollectionMethod,
                Source = entity.Source,
                ChainOfCustody = entity.ChainOfCustody,
                IsPreserved = entity.IsPreserved,
                IsVerified = entity.IsVerified,
                Metadata = entity.Metadata,
            };
        }
    }
}
