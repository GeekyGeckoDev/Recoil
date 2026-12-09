using Application.IRepos;
using Application.IServices;
using Domain.Enums;
using Shared.DTOs;
using Shared.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ConfigManager : IConfigManager
    {
        private readonly IConfigService _configService;

        private readonly IUserGetService _userGetService;

        private readonly IUnitOfWork _unitOfWork;

        public ConfigManager (IConfigService configService, IUserGetService userGetService, IUnitOfWork unitOfWork)
        {
            _configService = configService;
            _userGetService = userGetService;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateConfigAsync (Guid userId, ConfigCreateDto dto, CancellationToken cancellationToken)
        {
            await _unitOfWork.ExecuteAsync(async () =>
            {

                var creator = await _userGetService.GetUserByIdAsync(userId);

            if (creator == null ||
                (creator.Role != Role.Administrator))
            {
                throw new UnauthorizedAccessException(
                                    "User does not have permission to create alert configurations.");
            }

            var config = ConfigMapper.ToEntity(dto);

            config.CreatedAt = DateTime.UtcNow;

                await _configService.CreateConfigAsync(config);

            }, cancellationToken);


        }

        public async Task<List<ConfigTableViewDto>> GetAllConfigsAsync ()
        {
            var configs = await _configService.GetAllConfigsAsync();

            var configDtos = new List<ConfigTableViewDto>();

            foreach(var config in configs)
            {
                configDtos.Add(ConfigMapper.ToTableView(config));
            }

            return configDtos;
        }
    }
}
