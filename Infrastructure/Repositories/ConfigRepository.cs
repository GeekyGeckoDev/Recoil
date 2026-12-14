using Application.IRepos;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ConfigRepository : IConfigRepository
    {
        private readonly RecoilDbContext _context;

        public ConfigRepository (RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateConfigAsync (AlertConfig config)
        {
            await _context.AlertConfigs.AddAsync(config);
        }

        public async Task<AlertConfig?> GetConfigByAlertValueAsync (int alertValue)
        {
            return   _context.AlertConfigs
                .Where(ac => ac.AlertValue == alertValue)
                .FirstOrDefault();

        }

        public async Task<List<AlertConfig>> GetAllConfigsAsync ()
        {
            return  _context.AlertConfigs.ToList();
        }

        public async Task UpdateConfigAsync (AlertConfig config)
        {
            _context.AlertConfigs.Update(config);
        }

     
    }
}
