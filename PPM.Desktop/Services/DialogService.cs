using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using PPM.Desktop.Services.Interfaces;

namespace PPM.Desktop.Services
{
    public class DialogService : IDialogService
    {
        private readonly Func<Window?> _ownerAccessor;
        public DialogService(Func<Window?> ownerAccessor)
        {
            _ownerAccessor = ownerAccessor;
        }
        
        public async Task<bool> ConfirmAsync(string title, string message, string confirmText = "Confirm")
        {
            var owner = _ownerAccessor();
            var confirmed = false;
            
            if(owner is null)
                return false;

            var dialog = new Window
            {
                Title = title,
                Width = 460,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var confirmButton = new Button { Content = confirmText, MaxWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
            confirmButton.Classes.Add("accent");
            var cancelButton = new Button { Content = "Cancel", MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
            
            confirmButton.Click += (_, _) =>
            {
                confirmed = true;
                dialog.Close();
            };

            cancelButton.Click += (_, _) =>
            {
                dialog.Close();
            };

            dialog.Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(20),
                Spacing = 20,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Spacing = 8,
                        Children = { cancelButton, confirmButton }
                    }
                }
            };

            await dialog.ShowDialog(owner);
            return confirmed;
        }
    }
}