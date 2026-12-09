using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System.Security.Claims;

namespace APIAlert.Controllers
{
    [ApiController]
    [Route("api/config")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfigManager _configManager;

        public ConfigController (IConfigManager configManager)
        {
            _configManager = configManager;
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost("create-config")]
        public async Task<IActionResult> CreateConfigAsync([FromBody]ConfigCreateDto dto, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _configManager.CreateConfigAsync(userId, dto, cancellationToken);
            return Ok();
        }

        [Authorize]
        [HttpGet("get-all-configs")]
        public async Task<IActionResult> GetAllConfigsAsync ()
        {
            var configs = await _configManager.GetAllConfigsAsync();

            return Ok(configs);
        }
    }
}
