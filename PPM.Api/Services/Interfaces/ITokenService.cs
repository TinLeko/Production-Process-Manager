using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Api.Models;

namespace PPM.Api.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}