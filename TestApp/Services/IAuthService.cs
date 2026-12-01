using System;
using System.Threading;
using System.Threading.Tasks;
using TestApp.Models;

namespace TestApp.Services;

public interface IAuthService
{
    public UserDto? CurrentUser { get; }
    public bool IsAuthenticated { get; }
    public event Action? AuthStateChanged;

    public Task LoginAsync(string email, string password, CancellationToken ct = default);
    public Task RegisterAndLoginAsync(string email, string name, string password, CancellationToken ct = default);
    public Task LogoutAsync(CancellationToken ct = default);
    public Task<UserDto> FetchMeAsync(CancellationToken ct = default);
}