using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System.Security.Claims;

namespace APIShared.Controllers
{
    [ApiController]
    [Route("api/playbook")]
    public class PlaybookController : ControllerBase
    {
        private readonly IPlaybookManager _playbookManager;

        public PlaybookController(IPlaybookManager playbookManager)
        {
            _playbookManager = playbookManager;
        }


        [Authorize(Roles = "Administrator")]
        [HttpPost("create-playbook")]
        public async Task<IActionResult> CreatePlaybookAsync([FromBody] PlaybookCreateDto dto, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _playbookManager.HandlePlaybookCreationAsync(userId, dto, cancellationToken);
            return Ok();
        }
    }
}
