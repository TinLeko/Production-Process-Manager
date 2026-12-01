using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace PPM.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int? WorkPositionId { get; set; }
        public WorkPosition? WorkPosition { get; set; }
        public int RoleId { get; set; }
        public UserRole Role { get; set; } = null!;
    }
}