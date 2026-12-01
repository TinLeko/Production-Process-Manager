using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PPM.Api.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            string? value = principal.FindFirst("sub")?.Value;
            if (value == null)
            {
                value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            }
            if(!int.TryParse(value, out int id))
            {
                return -1;
            }

            return id;
        }
    }
}