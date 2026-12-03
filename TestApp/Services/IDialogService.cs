using System.Threading.Tasks;
using TestApp.ViewModels;

namespace TestApp.Services;

public interface IDialogService
{
    Task<bool?> ShowDialogAsync<TViewModel>() where TViewModel : ViewModelBase, IClosableDialog;
}