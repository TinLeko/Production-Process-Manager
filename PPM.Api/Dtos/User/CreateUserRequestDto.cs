using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Api.Dtos.User
{
    public class CreateUserRequestDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Must be at least 1 characters")]
        [MaxLength(50, ErrorMessage = "Can't be more than 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Must be at least 1 characters")]
        [MaxLength(50, ErrorMessage = "Can't be more than 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(5, ErrorMessage = "Must be at least 5 characters")]
        [MaxLength(200, ErrorMessage = "Can't be more than 200 characters")]
        public string Password { get; set; } = string.Empty;
        public int? WorkPositionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A role is required")]
        public int RoleId { get; set; }
    }
}