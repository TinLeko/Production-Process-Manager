using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using PPM.Desktop.Api;
using PPM.Desktop.Services.Interfaces;
using ReactiveUI;

namespace PPM.Desktop.ViewModels
{
    public sealed record PositionOption(int? Id, string Name);
    
    public class UsersViewModel : ViewModelBase
    {
        private readonly IPPMAPI _api;
        private readonly IDialogService _dialog;

        public UsersViewModel(IPPMAPI api, IDialogService dialog)
        {
            _api = api;
            _dialog = dialog;
            RefreshCommand = ReactiveCommand.CreateFromTask(LoadAsync);
        }

        public ObservableCollection<UserRowViewModel> Rows { get; } = new();
        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

        public Task LoadAsync() => TryRunAsync(async () =>
        {
            var users = await _api.GetUsersAsync();
            var positions = await _api.GetWorkPositionsAsync();

            var options = new List<PositionOption> { new(null, "(none)") };
            options.AddRange(positions.OrderBy(p => p.Name).Select(p => new PositionOption(p.Id, p.Name)));

            Rows.Clear();
            foreach (var user in users)
                Rows.Add(new UserRowViewModel(user, options, _api, LoadAsync, _dialog));
        });
    }
}