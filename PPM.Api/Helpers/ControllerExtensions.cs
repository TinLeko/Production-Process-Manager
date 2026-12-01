using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace PPM.Api.Helpers
{
    public static class ControllerExtensions
    {
        public static ObjectResult ApiProblem(this ControllerBase controller, int statusCode, string detail)
        {
            var title = statusCode switch
            {
                400 => "Bad request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not found",
                409 => "Conflict",
                _ => "Error"
            };

            return controller.Problem(detail: detail, statusCode: statusCode, title: title);
        }   
    }
}