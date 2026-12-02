using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IAlertManager
    {
        Task UpdateAlertAsync(AlertDto dto, Guid alertId);
    }
}
