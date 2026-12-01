using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Desktop.ViewModels;

namespace PPM.Desktop.Services.Interfaces
{
    public interface INavigationService
    {
        IObservable<ViewModelBase?> CurrentViewModelChanged { get; }
        bool CanGoBack { get; }

        void NavigateTo<TViewModel>(params object[] args) where TViewModel : ViewModelBase;
        void NavigateToRoot<TViewModel>(params object[] args) where TViewModel : ViewModelBase;
        void GoBack();
    }
}