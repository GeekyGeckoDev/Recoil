using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepos
{
    public interface IResponseTaskRepository
    {
        Task CreateResponseTaskAsync(ResponseTask task);

        Task UpdateResponseTaskAsync(ResponseTask task);
    }
}
