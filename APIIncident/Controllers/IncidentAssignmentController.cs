using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System.Security.Claims;

namespace APIIncident.Controllers
{

    [ApiController]
    [Route("api/incident-assignment")]
    public class IncidentAssignmentController: ControllerBase
    {
        private readonly IAssignmentManager _assignmentManager;

        public IncidentAssignmentController(IAssignmentManager assignmentManager)
        {
            _assignmentManager = assignmentManager;
        }

        [Authorize]
        [HttpPatch("update-assignment")]
        public async Task<IActionResult> UpdateAssignment(
     [FromBody] AssignmentUpdateDto dto,
     [FromQuery] Guid alertId, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            await _assignmentManager.UpdateIncidentAssignmentAsync(dto, userId,alertId, cancellationToken);

            return Ok();
        }

        [Authorize]
        [HttpGet("assignments/{userId}")]
        public async Task<IActionResult> GetAssignmentsByUserIdAsync(Guid userId)
        {
            var requestingUser = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var assignments = await _assignmentManager.GetIncidentAssignmentsByUserId(requestingUser, userId);
            return Ok(assignments);
        }

    }
}
