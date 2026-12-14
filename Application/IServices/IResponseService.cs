using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IResponseService
    {
        Task CreateResponseTaskAsync(ResponseTask task);

        Task UpdateResponseTaskAsync(ResponseTask task);
    }
}
