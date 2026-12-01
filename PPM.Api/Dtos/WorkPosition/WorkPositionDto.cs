using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Api.Dtos.PipelineStep;

namespace PPM.Api.Dtos.WorkPosition
{
    public class WorkPositionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<PipelineStepDto> Pipeline { get; set; } = new List<PipelineStepDto>();
    }
}