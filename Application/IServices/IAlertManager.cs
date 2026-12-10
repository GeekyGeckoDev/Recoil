using Shared.DTOs;
using Shared.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IAlertManager
    {
        Task UpdateAlertAsync(AlertDto dto, Guid alertId);

        Task<Guid> CreateAlertAsync(int responseStatus, CreateAlertRequest request, CancellationToken cancellation);
    }
}
