using PPM.Desktop.Services.Interfaces;
using ReactiveUI;

namespace PPM.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ObservableAsPropertyHelper<ViewModelBase?> _currentViewModel;

    public MainWindowViewModel(INavigationService navigation)
    {
        _currentViewModel = navigation.CurrentViewModelChanged.ToProperty(this, x => x.CurrentViewModel);
    }

    public ViewModelBase? CurrentViewModel => _currentViewModel.Value;
}
