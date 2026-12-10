using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IConfigService 
    {
        Task CreateConfigAsync(AlertConfig config);

        Task<AlertConfig> GetConfigByAlertValueAsync(int alertValue);

        Task<List<AlertConfig>> GetAllConfigsAsync();

        Task UpdateConfigAsync(AlertConfig config);

    }
}
