using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PPM.Api.Data;
using PPM.Api.Dtos.User;
using PPM.Api.Helpers;
using PPM.Api.Mappers;
using PPM.Api.Models;
using PPM.Api.Repository.Interfaces;
using PPM.Api.Services.Interfaces;

namespace PPM.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _hasher;
        private readonly IWorkPositionRepository _workPositionRepo;
        public UserController(IUserRepository userRepo, IWorkPositionRepository workPositionRepo,IPasswordHasher hasher)
        {
            _userRepo = userRepo;
            _hasher = hasher;
            _workPositionRepo = workPositionRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var users = await _userRepo.GetAllAsync(query);
            return Ok(users.Select(u => u.ToUserDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "User not found.");
            }
            return Ok(user.ToUserDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto userDto)
        {
            var email = userDto.Email.Trim().ToLowerInvariant();
            if (await _userRepo.EmailExistsAsync(email))
            {
                return this.ApiProblem(StatusCodes.Status409Conflict, $"A user with email '{email}' already exists.");
            }
            if (!await _userRepo.RoleExistsAsync(userDto.RoleId))
            {
                return this.ApiProblem(StatusCodes.Status400BadRequest, "The selected role does not exist.");
            }
            if (userDto.WorkPositionId is { } positionId && !await _workPositionRepo.WorkPositionExists(positionId))
            {
                return this.ApiProblem(StatusCodes.Status400BadRequest, "The selected work position does not exist.");
            }

            var userModel = userDto.ToUserFromCreateDto(_hasher);
            await _userRepo.CreateAsync(userModel);

            var createdUser = await _userRepo.GetByIdAsync(userModel.Id) ?? userModel;
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser.ToUserDto());
        }

        [HttpPut("{userId:int}/work-position")]
        public async Task<IActionResult> AssignWorkPosition([FromRoute]int userId, [FromBody] AssignWorkPositionRequestDto request)
        {
            if (request.WorkPositionId is { } positionId && !await _workPositionRepo.WorkPositionExists(positionId))
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "Work position not found.");
            }

            var user = await _userRepo.AssignWorkPositionAsync(userId, request.WorkPositionId);
            if (user == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "User not found.");
            }

            return Ok(user.ToUserDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var userModel = await _userRepo.DeleteAsync(id);
            if (userModel == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "User not found.");
            }
            return NoContent();
        }
    }
}