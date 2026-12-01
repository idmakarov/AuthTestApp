using System;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using TestApp.Models;
using TestApp.Services;

namespace TestApp.ViewModels;

public partial class ProfileViewModel : PageViewModelBase, IDisposable
{
    private static readonly HttpClient HttpClient = new();
    private readonly IAuthService _authService;

    [ObservableProperty]
    public partial Bitmap? AvatarBitmap { get; set; }

    public bool IsAuthenticated => _authService.IsAuthenticated;
    public UserDto? CurrentUser => _authService.CurrentUser;

    public ProfileViewModel(IAuthService authService)
    {
        Title = "Профиль (View_1)";
        _authService = authService;
        _authService.AuthStateChanged += OnAuthStateChanged;

        UpdateUserState();
    }

    private void OnAuthStateChanged() => UpdateUserState();

    private void UpdateUserState()
    {
        OnPropertyChanged(nameof(IsAuthenticated));
        OnPropertyChanged(nameof(CurrentUser));

        if (IsAuthenticated && !string.IsNullOrWhiteSpace(CurrentUser?.Avatar))
        {
            _ = LoadAvatarAsync(CurrentUser.Avatar);
        }
        else
        {
            AvatarBitmap = null;
        }
    }

    private async Task LoadAvatarAsync(string url)
    {
        try
        {
            var bytes = await HttpClient.GetByteArrayAsync(url);
            using var stream = new System.IO.MemoryStream(bytes);
            AvatarBitmap = new Bitmap(stream);
        }
        catch
        {
            AvatarBitmap = null;
        }
    }

    public void Dispose()
    {
        _authService.AuthStateChanged -= OnAuthStateChanged;
    }
}