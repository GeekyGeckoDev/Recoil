using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ImpactChangeService : IImpactChangeService
    {
        private readonly IImpactChangeRepository _impactChangeRepository;

        public ImpactChangeService(IImpactChangeRepository impactChangeRepository)
        {
            _impactChangeRepository = impactChangeRepository;
        }

        public async Task CreateImpactChangeAsync(IncidentImpactChange impactChange)
        {
            await _impactChangeRepository.CreateImpactChangeAsync(impactChange);
        }
    }
}
