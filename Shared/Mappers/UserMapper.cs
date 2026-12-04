using Domain.Entities;
using Shared.DTOs.EmployeeDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers
{
    public static class UserMapper
    {
            public static UserDto ToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                Email = user.Email,
                Password = null,
                Role = user.Role
            };
        }

        public static User ToUser(UserDto userDto)
        {
            return new User
            {
                FirstName = userDto.FirstName,
                Email = userDto.Email,
                Role = userDto.Role

            };
        }

        public static User ToNewUser(UserRegistrationDto userRegistrationDto)
        {
            return new User
            {
                FirstName = userRegistrationDto.FirstName,
                Email = userRegistrationDto.Email,


            };
        }

        public static UserInfoDto ToInfoDto (User user)
        {
            return new UserInfoDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            };
        }

        public static void UpdateUserFromDto(User user, UserUpdateDto userUpdateDto)
        {
            user.FirstName = userUpdateDto.FirstName;
            user.LastName = userUpdateDto.LastName;
            user.Email = userUpdateDto.Email;
        }

        public static void UpdateUserRoleFromDto(User user, UserRoleUpdateDto userRoleUpdateDto)
        {
            user.Role = userRoleUpdateDto.Role;
        }
    }
}
