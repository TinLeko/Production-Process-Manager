using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PPM.Desktop.Infrastructure;
using ReactiveUI;

namespace PPM.Desktop.ViewModels;

public abstract class ViewModelBase : ReactiveObject
{
    private bool _isBusy;
    private string? _errorMessage;

    public bool IsBusy
    {
        get => _isBusy;
        protected set => this.RaiseAndSetIfChanged(ref _isBusy, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        protected set
        {
            this.RaiseAndSetIfChanged(ref _errorMessage, value);
            this.RaisePropertyChanged(nameof(HasError));
        }
    }

    public bool HasError
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_errorMessage))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }

    protected async Task<bool> TryRunAsync(Func<Task> operation)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await operation();
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = await ApiErrorFormatter.FormatErrorAsync(ex);
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
