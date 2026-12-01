using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PPM.Api.Data;
using PPM.Api.Dtos.Authentication;
using PPM.Api.Helpers;
using PPM.Api.Mappers;

using PPM.Api.Repository.Interfaces;
using PPM.Api.Services;
using PPM.Api.Services.Interfaces;

namespace PPM.Api.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher _hasher;
        private readonly IUserRepository _userRepo;
        public AuthenticationController(IUserRepository userRepo, ITokenService tokenService, IPasswordHasher hasher)
        {
            _tokenService = tokenService;
            _hasher = hasher;
            _userRepo = userRepo;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var email = loginDto.Email.Trim().ToLowerInvariant();
            var user = await _userRepo.GetByEmailAsync(email);

            // Same message for an unknown email and a wrong password.
            if (user == null || !_hasher.Verify(loginDto.Password, user.Password))
            {
                return this.ApiProblem(StatusCodes.Status401Unauthorized, "Invalid email or password.");
            }

            return Ok(new LoginResponseDto
            {
                Token = _tokenService.CreateToken(user),
                User = user.ToUserDto()
            });
        }
    }
}