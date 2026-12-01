using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading.Tasks;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using PPM.Desktop.Services.Interfaces;
using PPM.Desktop.ViewModels;

namespace PPM.Desktop.Services
{
    public class NavigationService : INavigationService
    {
        private readonly Stack<ViewModelBase> _viewModelHistory = new();
        private readonly BehaviorSubject<ViewModelBase?> _currentViewModel = new(null);
        public IObservable<ViewModelBase?> CurrentViewModelChanged => _currentViewModel.AsObservable();
        private readonly IServiceProvider _services;
        public NavigationService(IServiceProvider services)
        {
            _services = services;
        }

        public bool CanGoBack => _viewModelHistory.Count > 0;

        public void GoBack()
        {
            if (_viewModelHistory.Count == 0)
            return;

            Show(_viewModelHistory.Pop());
        }

        public void NavigateTo<TViewModel>(params object[] args) where TViewModel : ViewModelBase
        {
            if(_currentViewModel.Value is { } current)
                _viewModelHistory.Push(current);

            Show(Create<TViewModel>(args));
        }

        public void NavigateToRoot<TViewModel>(params object[] args) where TViewModel : ViewModelBase
        {
            _viewModelHistory.Clear();
            Show(Create<TViewModel>(args));
        }

        private TViewModel Create<TViewModel>(object[] args) where TViewModel : ViewModelBase
        {
            return ActivatorUtilities.CreateInstance<TViewModel>(_services, args);
        }
        
        private void Show(ViewModelBase viewModel)
        {
            _currentViewModel.OnNext(viewModel);
            if(viewModel is INavigationAware aware)
            {
                _ = aware.OnNavigatedToAsync();
            }
        }
    }
}