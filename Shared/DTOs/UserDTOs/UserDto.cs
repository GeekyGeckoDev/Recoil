using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.EmployeeDTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public Role Role { get; set; }
    }

    public class UserRegistrationDto
    {
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UserInfoDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? ModifiedAt { get; set; }

        public Guid modifyingUserId { get; set; }
        public Role Role { get; set; }

    }

    public class UserUpdateDto
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
    }

    public class UserRoleUpdateDto
    {
        public Guid UserId { get; set; }
        public Role Role { get; set; }
    }

}
