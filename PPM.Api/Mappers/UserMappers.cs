using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using PPM.Api.Dtos.User;
using PPM.Api.Models;
using PPM.Api.Services.Interfaces;

namespace PPM.Api.Mappers
{
    public static class UserMappers
    {
        public static UserDto ToUserDto(this User userModel)
        {
            return new UserDto
            {
                Id = userModel.Id,
                FirstName = userModel.FirstName,
                LastName = userModel.LastName,
                Email = userModel.Email,
                WorkPositionId = userModel.WorkPositionId,
                WorkPositionName = userModel.WorkPosition?.Name,
                RoleId = userModel.RoleId,
                RoleName = userModel.Role?.Name ?? string.Empty
            };
        }

        public static User ToUserFromCreateDto(this CreateUserRequestDto userDto, IPasswordHasher hasher)
        {
            return new User
            {
                FirstName = userDto.FirstName.Trim(),
                LastName = userDto.LastName.Trim(),
                Email = userDto.Email.Trim().ToLowerInvariant(),
                Password = hasher.Hash(userDto.Password),
                WorkPositionId = userDto.WorkPositionId,
                RoleId = userDto.RoleId
            };
        }
    }
}