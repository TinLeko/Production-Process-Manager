using System;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Api.Models
{
    public class WorkPosition
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<User> Users { get; set; } = new List<User>();
        public List<PipelineStep> PipelineSteps = new List<PipelineStep>();
    }
}