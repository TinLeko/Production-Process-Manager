using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Api.Dtos.User;

namespace PPM.Api.Dtos.Authentication
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UserDto User { get; set; } = new UserDto();
    }
}