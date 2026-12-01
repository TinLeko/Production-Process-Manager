using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Api.Models
{
    public class PipelineStep
    {
        public int Id { get; set; }
        public int WorkPositionId { get; set; }
        public WorkPosition WorkPosition { get; set; } = null!;
        public int Order { get; set; }
        public string ActionKey { get; set; } = string.Empty;
    }
}