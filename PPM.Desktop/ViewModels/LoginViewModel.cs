using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using PPM.Desktop.Api;
using PPM.Desktop.Models;
using PPM.Desktop.Services.Interfaces;
using PPM.Desktop.Views;
using ReactiveUI;

namespace PPM.Desktop.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private string _email = string.Empty;
        private string _password = string.Empty;
        private readonly IPPMAPI _api;
        private readonly ISessionService _session;
        private readonly INavigationService _navigation;

        public LoginViewModel(IPPMAPI api, ISessionService session, INavigationService navigation)
        {
            _api = api;
            _session = session;
            _navigation = navigation;

            var canLogin = this.WhenAnyValue(
            x => x.Email, x => x.Password,
            (email, password) => !string.IsNullOrWhiteSpace(email) && !string.IsNullOrEmpty(password));

            LoginCommand = ReactiveCommand.CreateFromTask(LoginAsync, canLogin);
        }

        public string Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public ReactiveCommand<Unit, Unit> LoginCommand { get; }

        private async Task LoginAsync()
        {
        var succeeded = await TryRunAsync(async () =>
        {
            var response = await _api.LoginAsync(new LoginRequest { Email = Email.Trim(), Password = Password });
            _session.SignIn(response);
        });

        if (!succeeded)
            return;

        Password = string.Empty;

        // Show the interface that matches the privileges of the signed-in user.
        if (_session.IsAdmin)
            _navigation.NavigateToRoot<AdminViewModel>();
        else
            _navigation.NavigateToRoot<UserWorkstationViewModel>();
        }
    }
}