using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class ConfigMapper
    {
        public static AlertConfig ToEntity (ConfigCreateDto dto)
        {
            return new AlertConfig
            {
                AlertValue = dto.AlertValue,
                FailureThreshold = dto.FailureThreshold,
                SuccessThreshold = dto.SuccessThreshold,
                Description = dto.Description,
                IsActive = dto.IsActive,
                Severity = dto.Severity,
                Source = dto.Source
            };

        }

        public static ConfigTableViewDto ToTableView (AlertConfig config)
        {
            return new ConfigTableViewDto
            {
                Id = config.Id,
                AlertValue = config.AlertValue,
                FailureThreshold = config.FailureThreshold,
                SuccessThreshold = config.SuccessThreshold,
                Severity = config.Severity,
                IsActive = config.IsActive
            };
        }
    }
}
