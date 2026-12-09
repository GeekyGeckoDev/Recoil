using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IConfigManager
    {
        Task CreateConfigAsync(Guid userId, ConfigCreateDto dto, CancellationToken cancellationToken);

        Task<List<ConfigTableViewDto>> GetAllConfigsAsync();
    }
}
