using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ResponseTaskRepository
    {
        private readonly RecoilDbContext _context;

        public ResponseTaskRepository(RecoilDbContext context)
        {
            _context = context;
        }

        public async Task CreateResponseTaskAsync (ResponseTask task)
        {
            await _context.ResponseTasks.AddAsync(task);
        }

        public async Task UpdateResponseTaskAsync (ResponseTask task)
        {
            _context.ResponseTasks.Update(task);
        }

    }
}
