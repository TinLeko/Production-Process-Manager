using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Api.Dtos.WorkPosition
{
    public class UpdateWorkPositionRequestDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Must be at least 1 character")]
        [MaxLength(100, ErrorMessage = "Can't be more than 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Must be at least 1 character")]
        [MaxLength(1000, ErrorMessage = "Can't be more than 1000 characters")]
        public string Description { get; set; } = string.Empty;
    }
}