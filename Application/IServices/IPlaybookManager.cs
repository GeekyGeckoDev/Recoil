using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IPlaybookManager
    {
        Task HandlePlaybookCreationAsync(Guid creatorId, PlaybookCreateDto dto, CancellationToken cancellationToken);

    }
}
