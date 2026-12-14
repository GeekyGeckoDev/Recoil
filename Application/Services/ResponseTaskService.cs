using Application.IRepos;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ResponseTaskService
    {
        private IResponseTaskRepository _taskRepository;

        public ResponseTaskService(IResponseTaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task CreateResponseTaskAsync (ResponseTask task)
        {
            await _taskRepository.CreateResponseTaskAsync(task);
        }

        public async Task UpdateResponseTaskAsync(ResponseTask task)
        {
            await _taskRepository.UpdateResponseTaskAsync(task);
        }
    }
}
