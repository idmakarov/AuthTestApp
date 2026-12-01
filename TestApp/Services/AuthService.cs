using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TestApp.Models;

namespace TestApp.Services;

public partial class AuthService(HttpClient httpClient) : ObservableObject, IAuthService
{
    private const string AuthApiUrl = "api/auth/";
    private string? _accessToken;
    private string? _refreshToken;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAuthenticated))]
    public partial UserDto? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public event Action? AuthStateChanged;

    public async Task LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            $"{AuthApiUrl}/login",
            new LoginRequestDto(email, password),
            ct);

        await EnsureSuccessAsync(response, ct);
        
        var rawContent = await response.Content.ReadAsStringAsync(ct);

        if (rawContent.TrimStart().StartsWith('<'))
        {
            var preview = rawContent.Length > 150 ? rawContent[..150] : rawContent;
            throw new InvalidOperationException(
                $"Сервер вернул HTML вместо JSON по адресу {response.RequestMessage?.RequestUri}. Ответ: {preview}");
        }

        var authData = await response.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: ct)
                       ?? throw new InvalidOperationException("Пустой ответ от сервера.");

        _accessToken = authData.AccessToken;
        _refreshToken = authData.RefreshToken;
        if (!string.IsNullOrWhiteSpace(_accessToken))
        {
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);
        }
        
        CurrentUser = authData.User;
        AuthStateChanged?.Invoke();
    }

    public async Task RegisterAndLoginAsync(string email, string name, string password, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            $"{AuthApiUrl}/register",
            new RegisterRequestDto(email, name, password),
            ct);

        await EnsureSuccessAsync(response, ct);

        await LoginAsync(email, password, ct);
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        try
        {
            await httpClient.PostAsync($"{AuthApiUrl}/logout", null, ct);
        }
        finally
        {
            _accessToken = null;
            _refreshToken = null;
            httpClient.DefaultRequestHeaders.Authorization = null;
            CurrentUser = null;
            AuthStateChanged?.Invoke();
        }
    }

    public async Task<UserDto> FetchMeAsync(CancellationToken ct)
    {
        var meResponse = await httpClient.GetAsync($"{AuthApiUrl}/me", ct);
        await EnsureSuccessAsync(meResponse, ct);

        return await meResponse.Content.ReadFromJsonAsync<UserDto>(cancellationToken: ct)
               ?? throw new InvalidOperationException("Не удалось получить профиль пользователя.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode) return;

        var errorBody = await response.Content.ReadAsStringAsync(ct);
        throw new HttpRequestException($"Ошибка API ({(int)response.StatusCode}): {errorBody}");
    }
}