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
    public class PlaybookManager : IPlaybookManager
    {
        private readonly IPlaybookService _playbook;

        private readonly IPlaybookStepService _playbookStep;

        private readonly IUserGetService _userGetService;

        private IUnitOfWork _unitOfWork;

        public PlaybookManager(IPlaybookService playbook, IPlaybookStepService playbookStep,IUserGetService userGetService, IUnitOfWork unitOfWork)
        {
            _playbook = playbook;
            _playbookStep = playbookStep;
            _userGetService = userGetService;
            _unitOfWork = unitOfWork;
        }

        public async Task HandlePlaybookCreationAsync (Guid creatorId, PlaybookCreateDto dto, CancellationToken cancellationToken)
        {
            await _unitOfWork.ExecuteAsync(async () =>
            {
                var creator = await _userGetService.GetUserByIdAsync(creatorId);

                if(creator == null || creator.Role != Role.Administrator)
                {
                    throw new UnauthorizedAccessException(
                                 "User does not have permission to create Playbooks");
                }

               await _playbook.CreatePlaybookAsync(PlaybookMapper.ToNewEntity(dto));

                var steps = PlaybookMapper.ToList(dto.Steps);

                foreach (var step in steps)
                {

                    await _playbookStep.CreatePlaybookStepAsync(step);

                }

            }, cancellationToken);

        }
    }
}
