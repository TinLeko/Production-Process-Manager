using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PPM.Api.Data;
using PPM.Api.Dtos.WorkPosition;
using PPM.Api.Helpers;
using PPM.Api.Mappers;
using PPM.Api.Repository.Interfaces;

namespace PPM.Api.Controllers
{
    [Route("api/work-positions")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class WorkPositionController : ControllerBase
    {
        private readonly IWorkPositionRepository _workPositionRepo;
        public WorkPositionController(ApplicationDBContext context, IWorkPositionRepository workPositionRepo)
        {
            _workPositionRepo = workPositionRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var workPositions = await _workPositionRepo.GetAllAsync(query);
            return Ok(workPositions.Select(w => w.ToWorkPositionDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var workPosition = await _workPositionRepo.GetByIdAsync(id);
            if (workPosition == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "Work position not found.");
            }
            return Ok(workPosition.ToWorkPositionDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkPositionRequestDto workPositionDto)
        {
            if (await _workPositionRepo.NameExistsAsync(workPositionDto.Name))
            {
                return this.ApiProblem(StatusCodes.Status409Conflict, $"A work position named '{workPositionDto.Name.Trim()}' already exists.");
            }
            var workPositionModel = workPositionDto.ToWorkPositionFromCreateDto();
            await _workPositionRepo.CreateAsync(workPositionModel);
            return CreatedAtAction(nameof(GetById), new { id = workPositionModel.Id }, workPositionModel.ToWorkPositionDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateWorkPositionRequestDto updateDto)
        {
            if (await _workPositionRepo.NameExistsAsync(updateDto.Name, excludeId: id))
            {
                return this.ApiProblem(StatusCodes.Status409Conflict, $"A work position named '{updateDto.Name.Trim()}' already exists.");
            }
            var workPositionModel = await _workPositionRepo.UpdateAsync(id, updateDto);
            if (workPositionModel == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "Work position not found.");
            }
            return Ok(workPositionModel.ToWorkPositionDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var workPositionModel = await _workPositionRepo.DeleteAsync(id);
            if (workPositionModel == null)
            {
                return this.ApiProblem(StatusCodes.Status404NotFound, "Work position not found.");
            }
            return NoContent();
        }
    }
}