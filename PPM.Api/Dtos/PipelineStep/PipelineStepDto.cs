using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Api.Dtos.PipelineStep
{
    public class PipelineStepDto
    {
        public int Order { get; set; }
        public string ActionKey { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }
}