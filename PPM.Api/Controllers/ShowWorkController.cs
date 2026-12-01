using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPM.Api.Data;
using PPM.Api.Repository.Interfaces;
using PPM.Api.Helpers;
using PPM.Api.Mappers;

namespace PPM.Api.Controllers
{
    [ApiController]
    [Route("api/me")]
    [Authorize]
    public class ShowWorkController : ControllerBase
    {
        private readonly IWorkPositionRepository _workPositions;
        public ShowWorkController(IWorkPositionRepository workPositions)
        {
            _workPositions = workPositions;
        }

        [HttpGet("work-position")]
        public async Task<IActionResult> GetWorkPosition()
        {
            var userId = User.GetUserId();
            if (userId == -1)
            {
                return this.ApiProblem(StatusCodes.Status401Unauthorized, "Invalid access token.");
            }

            var workPosition = await _workPositions.GetUserWorkPositionAsync(userId);
            if (workPosition == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "You have no work position assigned.");
            }

            return Ok(workPosition.ToWorkPositionDto());
        }
    }
}