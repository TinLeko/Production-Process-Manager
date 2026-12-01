using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Desktop.Models;

namespace PPM.Desktop.Services.Interfaces
{
    public interface ISessionService
    {
        string? Token { get; }
        UserDto? CurrentUser { get; }
        bool IsAuthenticated { get; }
        bool IsAdmin { get; }

        void SignIn(LoginResponse response);
        void SignOut();
    }
}