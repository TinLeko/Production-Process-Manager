using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using PPM.Desktop.Api;
using PPM.Desktop.Models;
using PPM.Desktop.Services.Interfaces;
using ReactiveUI;

namespace PPM.Desktop.ViewModels
{
    public class UserRowViewModel : ViewModelBase
    {
        private readonly IPPMAPI _api;
        private readonly UserDto _user;

        private PositionOption? _selectedOption;
        private int? _assignedPositionId;
        private readonly Func<Task?> _onDeleted;
        private readonly IDialogService _dialog;

        public UserRowViewModel(UserDto user, IReadOnlyList<PositionOption> options, IPPMAPI api,
        Func<Task?> onDeleted, IDialogService dialog)
        {
            _api = api;
            _user = user;
            Options = options;
            _assignedPositionId = user.WorkPositionId;
            _selectedOption = options.FirstOrDefault(o => o.Id == user.WorkPositionId) ?? options[0];
            _onDeleted = onDeleted;
            _dialog = dialog;
            
            var canAssign = this.WhenAnyValue(x => x.SelectedOption, x => x.AssignedPositionId,
                (option, assigned) => option is not null && option.Id != assigned);

            AssignCommand = ReactiveCommand.CreateFromTask(AssignAsync, canAssign);
            DeleteCommand = ReactiveCommand.CreateFromTask(DeleteAsync);
        }

        public string FullName => $"{_user.FirstName} {_user.LastName}";
        public string Email => _user.Email;
        public string RoleText => _user.RoleName;

        public IReadOnlyList<PositionOption> Options { get; }

        public PositionOption? SelectedOption
        {
            get => _selectedOption;
            set => this.RaiseAndSetIfChanged(ref _selectedOption, value);
        }

        public int? AssignedPositionId
        {
            get => _assignedPositionId;
            private set => this.RaiseAndSetIfChanged(ref _assignedPositionId, value);
        }

        public ReactiveCommand<Unit, Unit> AssignCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

        private async Task AssignAsync()
        {
            await TryRunAsync(async () =>
            {
                var request = new AssignWorkPositionRequest
                {
                    WorkPositionId = SelectedOption!.Id
                };

                var updated = await _api.AssignWorkPositionAsync(_user.Id, request);

                AssignedPositionId = updated.WorkPositionId;
            });
        }

        private async Task DeleteAsync()
        {
            var confirmed = await _dialog.ConfirmAsync("Deleting the selected user.",
                $"Delete User?");

            if (!confirmed)
                return;

            var deleted = await TryRunAsync(() => _api.DeleteUserAsync(_user.Id));
            if (deleted)
            {
                if (_onDeleted is not null)
                {
                    await _onDeleted();
                }
            }
        }
    }
}