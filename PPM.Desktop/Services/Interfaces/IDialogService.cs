using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Desktop.Services.Interfaces
{
    public interface IDialogService
    {
        Task<bool> ConfirmAsync(string title, string message, string confirmText = "Confirm");
    }
}