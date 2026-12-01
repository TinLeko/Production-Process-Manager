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
using ReactiveUI;

namespace PPM.Desktop.ViewModels
{
    public sealed record WorkPositionEditorArgs(WorkPositionDto? Position);
    public class WorkPositionEditorViewModel : ViewModelBase
    {
        private readonly IPPMAPI _api;
        private readonly INavigationService _navigation;
        private readonly int? _id;
        private string _name = string.Empty;
        private string _description = string.Empty;

        public string Title => _id is null ? "New work position" : "Edit work position";

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        public string Description
        {
            get => _description;
            set => this.RaiseAndSetIfChanged(ref _description, value);
        }

        public WorkPositionEditorViewModel(IPPMAPI api, INavigationService navigation, WorkPositionEditorArgs args)
        {
            _api = api;
            _navigation = navigation;

            if (args.Position is { } position)
            {
                _id = position.Id;
                _name = position.Name;
                _description = position.Description;
            }

            var canSave = this.WhenAnyValue(
                x => x.Name, x => x.Description,
                (name, description) => !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(description));

            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync, canSave);
            CancelCommand = ReactiveCommand.Create(_navigation.GoBack);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task SaveAsync()
        {
            var saved = await TryRunAsync(async () =>
            {
                var request = new SaveWorkPositionRequest { Name = Name.Trim(), Description = Description.Trim() };

                if (_id is { } id)
                    await _api.UpdateWorkPositionAsync(id, request);
                else
                    await _api.CreateWorkPositionAsync(request);
            });
            if (saved)
                _navigation.GoBack();
        }
    }
}