using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TestApp.Services;

public interface IClosableDialog
{
    string Title => string.Empty;
    event Action<bool?>? RequestClose;
}

public interface IDialogService
{
    Task<bool?> ShowDialogAsync<TViewModel>() where TViewModel : ObservableObject, IClosableDialog;
}