using PPM.Api.Dtos.PipelineStep;
using PPM.Api.Dtos.WorkPosition;
using PPM.Api.Models;

namespace PPM.Api.Mappers
{
    public static class WorkPositionMappers
    {
        public static WorkPositionDto ToWorkPositionDto(this WorkPosition workPositionModel)
        {
            return new WorkPositionDto
            {
                Id = workPositionModel.Id,
                Name = workPositionModel.Name,
                Description = workPositionModel.Description,
                Pipeline = workPositionModel.PipelineSteps.OrderBy(s => s.Order)
                    .Select(s => new PipelineStepDto
                    {
                        Order = s.Order,
                        ActionKey = s.ActionKey,
                        DisplayName = s.ActionKey
                    }).ToList()
            };
        }

        public static WorkPosition ToWorkPositionFromCreateDto(this CreateWorkPositionRequestDto workPositionDto)
        {
            return new WorkPosition
            {
                Name = workPositionDto.Name.Trim(),
                Description = workPositionDto.Description.Trim()
            };
        }
    }
}