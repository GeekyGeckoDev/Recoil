using Domain.Enums;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IImpactChangeManager
    {
        Task CreateImpactChangeAsync(Guid modifierId, ImpactChangeCreateDto dto, ServiceStatus prevStatus);
    }
}
