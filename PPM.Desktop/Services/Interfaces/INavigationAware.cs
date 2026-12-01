using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PPM.Desktop.Services.Interfaces
{
    public interface INavigationAware
    {
        Task OnNavigatedToAsync();
    }
}