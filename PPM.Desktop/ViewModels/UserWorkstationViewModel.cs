using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Reactive;
using System.Threading.Tasks;
using PPM.Desktop.Api;
using PPM.Desktop.Models;
using PPM.Desktop.Services.Interfaces;
using ReactiveUI;
using Refit;

namespace PPM.Desktop.ViewModels
{
    public class UserWorkstationViewModel : ViewModelBase, INavigationAware
    {
        private readonly IPPMAPI _api;

        private string _positionName = string.Empty;
        private string _positionDescription = string.Empty;
        private bool _hasPosition;

        public string FullName { get; }

        public ObservableCollection<PipelineStepDto> Steps { get; } = new();

        public bool HasNoSteps => _hasPosition && Steps.Count == 0;

        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }

        public UserWorkstationViewModel(IPPMAPI api, ISessionService session, INavigationService navigation)
        {
            _api = api;
            var user = session.CurrentUser;

            if(user is null)
            {
                FullName = string.Empty;
            }
            else
            {
                FullName = $"{user.FirstName} {user.LastName}";
            }

            RefreshCommand = ReactiveCommand.CreateFromTask(LoadAsync);
            LogoutCommand = ReactiveCommand.Create(() =>
            {
                session.SignOut();
                navigation.NavigateToRoot<LoginViewModel>();
            });
            
        }


        public string PositionName
        {
            get => _positionName;
            private set => this.RaiseAndSetIfChanged(ref _positionName, value);
        }

        public string PositionDescription
        {
            get => _positionDescription;
            private set => this.RaiseAndSetIfChanged(ref _positionDescription, value);
        }

        public bool HasPosition
        {
            get => _hasPosition;
            private set
            {
                this.RaiseAndSetIfChanged(ref _hasPosition, value);
                this.RaisePropertyChanged(nameof(HasNoPosition));
                this.RaisePropertyChanged(nameof(HasNoSteps));
            }
        }
        public bool HasNoPosition => !_hasPosition;

        private async Task LoadAsync()
        {
            await TryRunAsync(async () =>
            {
                try
                {
                    var position = await _api.GetMyWorkPositionAsync();

                    PositionName = position.Name;
                    PositionDescription = position.Description;

                    Steps.Clear();
                    var orderedSteps = position.Pipeline.OrderBy(s => s.Order);
                    foreach (var step in orderedSteps)
                    {
                        Steps.Add(step);
                    }

                    HasPosition = true;
                    this.RaisePropertyChanged(nameof(HasNoSteps));
                }
                catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
                {
                    HasPosition = false;
                    PositionName = string.Empty;
                    PositionDescription = string.Empty;
                    Steps.Clear();
                }
            });
        }

        public Task OnNavigatedToAsync()
        {
            return LoadAsync();
        }
    }
}