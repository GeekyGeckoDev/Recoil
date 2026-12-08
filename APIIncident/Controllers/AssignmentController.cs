using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System.Security.Claims;

namespace APIIncident.Controllers
{

    [ApiController]
    [Route("api/incident-assignment")]
    public class AssignmentController: ControllerBase
    {
        private readonly IAssignmentManager _assignmentManager;

        public AssignmentController(IAssignmentManager assignmentManager)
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

        [Authorize]
        [HttpGet("assignments-by-incident/{incidentId}")]
        public async Task<IActionResult> GetAssignmentsByIncidentIdAsync(Guid incidentId)
        {
            var requestingUser = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var assignments = await _assignmentManager.GetAssignmentsByIncidentIdAsync(requestingUser, incidentId);
            return Ok(assignments);
        }

    }
}
