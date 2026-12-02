using System.Threading;
using System.Threading.Tasks;

namespace TestApp.Services;

public interface IApiClient
{
    void SetBearerToken(string? token);
    Task<TResponse> GetAsync<TResponse>(string endpoint, CancellationToken ct = default);
    Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest payload, CancellationToken ct = default);
    Task PostAsync(string endpoint, CancellationToken ct = default);
}