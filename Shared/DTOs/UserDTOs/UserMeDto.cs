using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.UserDTOs
{
    public class UserMeDto
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string Email { get; set; }

        public Role Role { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
