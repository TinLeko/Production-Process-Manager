using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using PPM.Desktop.Services.Interfaces;
using ReactiveUI;

namespace PPM.Desktop.ViewModels
{
    public class AdminViewModel : ViewModelBase, INavigationAware
    {
        public async Task OnNavigatedToAsync()
        {
            await Task.WhenAll(WorkPositions.LoadAsync(), Users.LoadAsync());
        }

        public string SignedInAs { get; }
        public WorkPositionsViewModel WorkPositions { get; }
        public UsersViewModel Users { get; }
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }

        public AdminViewModel(ISessionService session, INavigationService navigation,
        WorkPositionsViewModel workPositions, UsersViewModel users)
        {
            WorkPositions = workPositions;
            Users = users;

            var user = session.CurrentUser;
            if (user is null)
            {
                SignedInAs = string.Empty;
            }
            else
            {
                SignedInAs = $"{user.FirstName} {user.LastName} ({user.RoleName})";
            }

            LogoutCommand = ReactiveCommand.Create(() =>
            {
                session.SignOut();
                navigation.NavigateToRoot<LoginViewModel>();
            });
        }
    }
}