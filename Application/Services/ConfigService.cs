using Application.IRepos;
using Application.IServices;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ConfigService : IConfigService
    {
        private readonly IConfigRepository _configRepository;

        public ConfigService (IConfigRepository configRepository)
        {
            _configRepository = configRepository;
        }

        public async Task CreateConfigAsync (AlertConfig config)
        {
            await _configRepository.CreateConfigAsync(config);
        }

        public async Task<AlertConfig> GetConfigByAlertValueAsync (string alertValue)
        {
            return await _configRepository.GetConfigByAlertValueAsync(alertValue);
        }

        public async Task<List<AlertConfig>> GetAllConfigsAsync ()
        {
            return await _configRepository.GetAllConfigsAsync();
        }

        public async Task UpdateConfigAsync (AlertConfig config)
        {
            await _configRepository.UpdateConfigAsync(config);
        }
    }
}
