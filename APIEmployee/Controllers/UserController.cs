using Application.IServices;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.EmployeeDTOs;
using System.Security.Claims;

namespace APIAuthentication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserManagerService _userManagerService;

        public UserController(IUserManagerService userManagerService)
        {
            _userManagerService = userManagerService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] UserRegistrationDto dto)
        {
            var result = await _userManagerService.RegisterUserAsync(dto);

            if (!result.IsAllowed)
                return BadRequest(result.Message);

            return Ok(result);
        }


        [HttpGet("get-users")]
        public async Task<IActionResult> GetAllUsersAsync ()
        {
            var result = await _userManagerService.GetAllUsersAsync();

            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUserAsync()
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _userManagerService.GetUserByIdAsync(userId);
            return Ok(result);
        }

        [HttpGet("users/{userId}")]
        public async Task<IActionResult> GetUserInfoByIdAsync(Guid userId)
        {
            var requestingUserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _userManagerService.GetUserInfoById(requestingUserId, userId);

            return Ok(result);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPatch("{userId}/role")]
        public async Task<IActionResult> UpdateUserRoleAsync([FromBody] UserRoleUpdateDto userRoleUpdateDto)
        {
            var modifyingUserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _userManagerService.UpdateUserRoleAsync(modifyingUserId, userRoleUpdateDto.UserId, userRoleUpdateDto);

            if (!result.IsAllowed)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [Authorize]
        [HttpPatch("{userId}")]
        public async Task<IActionResult> UpdateUserAsync(Guid userId, [FromBody] UserUpdateDto userUpdateDto)
        {
            var modifyingUserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _userManagerService.UpdateUserAsync(userUpdateDto, modifyingUserId);

            if (!result.IsAllowed)
                return BadRequest(result.Message);

            return Ok(result);
        }

    }
}


