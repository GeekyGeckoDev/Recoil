using Application.IServices;
using Domain.Entities;
using Domain.Enums;
using Shared.DTOs;
using Shared.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ImpactChangeManager : IImpactChangeManager
    {
        private readonly IImpactChangeService _impactChangeService;

        public ImpactChangeManager(IImpactChangeService impactChangeService)
        {
            _impactChangeService = impactChangeService;
        }

        public async Task CreateImpactChangeAsync(Guid modifierId, ImpactChangeCreateDto dto, ServiceStatus prevStatus)
        {
            var impact = ImpactChangeMapper.ToEntity(dto);

            impact.ModifiedBy = modifierId;
            impact.PreviousImpact = prevStatus;

            await _impactChangeService.CreateImpactChangeAsync(impact);



        }
    }
}
