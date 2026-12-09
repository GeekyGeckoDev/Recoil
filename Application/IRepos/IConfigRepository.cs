using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IConfigRepository
    {
        Task CreateConfigAsync(AlertConfig config);

        Task<AlertConfig> GetConfigByAlertValueAsync(string alertValue);

        Task<List<AlertConfig>> GetAllConfigsAsync();

        Task UpdateConfigAsync(AlertConfig config);

    }
}
