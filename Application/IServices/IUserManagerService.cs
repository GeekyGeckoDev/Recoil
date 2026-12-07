using Domain.DomainRules;
using Shared.DTOs.EmployeeDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IUserManagerService
    {
        Task<RuleResult> RegisterUserAsync(UserRegistrationDto userRegistrationDto);

        Task<List<UserInfoDto>> GetAllUsersAsync();

        Task<UserInfoDto> GetUserByIdAsync(Guid userId);

        Task<UserInfoDto> GetUserInfoById(Guid requestingUserId, Guid userId);

        Task<RuleResult> UpdateUserRoleAsync(Guid modifyingUserId, Guid userId, UserRoleUpdateDto userRoleUpdateDto);

        Task<RuleResult> UpdateUserAsync(UserUpdateDto userUpdateDto, Guid modifyingUserId);
    }
}
