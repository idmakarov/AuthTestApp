using System;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using TestApp.Views;

namespace TestApp.Services;

public class DialogService(
    IServiceProvider serviceProvider,
    IApplicationLifetime appLifeTime) : IDialogService
{
    public async Task<bool?> ShowDialogAsync<TViewModel>() where TViewModel : ObservableObject, IClosableDialog
    {
        var lifetime = appLifeTime as IClassicDesktopStyleApplicationLifetime;
        var topLevel = lifetime?.MainWindow;

        if (topLevel is null) return null;
        
        var viewModel = serviceProvider.GetRequiredService<TViewModel>();
        
        var dialogWindow = new DialogWindow
        {
            DataContext = viewModel
        };

        void OnRequestClose(bool? result) => dialogWindow.Close(result);
        viewModel.RequestClose += OnRequestClose;

        try
        {
            return await dialogWindow.ShowDialog<bool?>(topLevel);
        }
        finally
        {
            viewModel.RequestClose -= OnRequestClose;
        }
    }
}