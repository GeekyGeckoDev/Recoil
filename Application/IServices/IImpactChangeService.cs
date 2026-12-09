using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IImpactChangeService
    {
        Task CreateImpactChangeAsync(IncidentImpactChange impactChange);
    }
}
