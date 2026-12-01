using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using PPM.Desktop.Api;
using PPM.Desktop.Models;
using PPM.Desktop.Services.Interfaces;
using PPM.Desktop.Views;
using ReactiveUI;

namespace PPM.Desktop.ViewModels
{
    public class WorkPositionsViewModel : ViewModelBase
    {
        private readonly IPPMAPI _api;
        private readonly INavigationService _navigation;
        private readonly IDialogService _dialogs;
        private WorkPositionDto? _selectedItem;

        public WorkPositionsViewModel(IPPMAPI api, INavigationService navigation, IDialogService dialogs)
        {
            _api = api;
            _navigation = navigation;
            _dialogs = dialogs;

            var hasSelection = this.WhenAnyValue(x => x.SelectedItem).Select(item => item is not null);

            RefreshCommand = ReactiveCommand.CreateFromTask(LoadAsync);

            AddCommand = ReactiveCommand.Create(() => 
            _navigation.NavigateTo<WorkPositionEditorViewModel>(new WorkPositionEditorArgs(null)));

            EditCommand = ReactiveCommand.Create(() =>
            _navigation.NavigateTo<WorkPositionEditorViewModel>(new WorkPositionEditorArgs(SelectedItem)), hasSelection);

            DeleteCommand = ReactiveCommand.CreateFromTask(DeleteAsync, hasSelection);
        }

        public WorkPositionDto? SelectedItem
        {
            get => _selectedItem;
            set => this.RaiseAndSetIfChanged(ref _selectedItem, value);
        }

        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
        public ReactiveCommand<Unit, Unit> AddCommand { get; }
        public ReactiveCommand<Unit, Unit> EditCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

        public ObservableCollection<WorkPositionDto> Items { get; } = new();
        
        public async Task LoadAsync()
        {
            await TryRunAsync(async () =>
            {
                var positions = await _api.GetWorkPositionsAsync();

                Items.Clear();
                foreach (var position in positions)
                {
                    Items.Add(position);
                }
            });
        }

        private async Task DeleteAsync()
        {
            if (SelectedItem is not { } position)
                return;

            var confirmed = await _dialogs.ConfirmAsync("Delete work position",
                $"Delete \"{position.Name}\"? Users assigned to it become unassigned.", "Delete");

            if (!confirmed)
                return;

            var deleted = await TryRunAsync(() => _api.DeleteWorkPositionAsync(position.Id));
            if (deleted)
                await LoadAsync();
        }

        
    }
}