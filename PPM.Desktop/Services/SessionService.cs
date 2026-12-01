using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Desktop.Models;
using PPM.Desktop.Services.Interfaces;

namespace PPM.Desktop.Services
{
    public class SessionService : ISessionService
    {
        public string? Token { get; private set; }

        public UserDto? CurrentUser { get; private set; }

        public bool IsAuthenticated
        {
            get
            {
                if (Token is not null && CurrentUser is not null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool IsAdmin
        {
            get
            {
                if(CurrentUser?.RoleName == "Admin")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public void SignIn(LoginResponse response)
        {
            Token = response.Token;
            CurrentUser = response.User;
        }

        public void SignOut()
        {
            Token = null;
            CurrentUser = null;
        }
    }
}