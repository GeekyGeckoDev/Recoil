using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System.Security.Claims;

namespace APIIncident.Controllers
{

    [ApiController]
    [Route("api/incident")]
    public class IncidentController : ControllerBase
    {
        private readonly IIncidentManager _incidentManager;

        public IncidentController(IIncidentManager incidentManager)
        {
            _incidentManager = incidentManager;
        }

        [Authorize]
        [HttpGet("get-user-incidents")]
        public async Task<IActionResult> GetIncidentsFromUserId()
        {
            
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _incidentManager.GetIncidentsFromUserIdAsync(userId);



            return Ok(result);
        }

        [Authorize]
        [HttpGet("get-incidents-by-role")]
        public async Task<IActionResult> GetIncidentsByRole()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _incidentManager.GetIncidentsRoleBaseAsync(userId);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("get-incident/{incidentId}")]

        public async Task<IActionResult> GetIncidentByIdAsync(Guid incidentId)
        {
            var result = await _incidentManager.GetIncidentByIdAsync(incidentId);

            return Ok(result);
        }

        [Authorize(Roles = "Administrator,SecurityAnalyst,IncidentResponder")]
        [HttpPatch("update-incident")]
        public async Task<IActionResult> UpdateIncidentAsync([FromBody] IncidentUpdateDto dto, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _incidentManager.UpdateIncidentAsync(userId, dto, cancellationToken);
            return Ok();
        }

    }
}
