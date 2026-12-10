using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace TaskTracker.Web.Services;

public sealed class AuthService(
    IHttpClientFactory clients,
    ProtectedSessionStorage sessionStorage)
{
    private const string TokenKey = "tasktracker.access-token";
    private readonly HttpClient _client = clients.CreateClient("TaskTrackerApi");
    private Task? _initializationTask;

    public string? AccessToken { get; private set; }
    public bool IsInitialized { get; private set; }
    public bool IsLoggedIn => !string.IsNullOrWhiteSpace(AccessToken);

    public Task InitializeAsync() =>
        _initializationTask ??= RestoreTokenAsync();

    private async Task RestoreTokenAsync()
    {
        var result = await sessionStorage.GetAsync<string>(TokenKey);
        AccessToken = result.Success ? result.Value : null;
        IsInitialized = true;
    }

    public async Task<string?> LoginAsync(
        string userName,
        string password,
        CancellationToken cancellationToken = default)
    {
        using var response = await _client.PostAsJsonAsync(
            "api/auth/login",
            new { UserName = userName, Password = password },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var details = await response.Content.ReadAsStringAsync(cancellationToken);
            return string.IsNullOrWhiteSpace(details)
                ? $"Login failed ({(int)response.StatusCode})."
                : details;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(
            cancellationToken: cancellationToken);

        if (string.IsNullOrWhiteSpace(result?.AccessToken))
            throw new InvalidOperationException("The login response did not contain an access token.");

        AccessToken = result.AccessToken;
        await sessionStorage.SetAsync(TokenKey, AccessToken);
        IsInitialized = true;

        return null;
    }

    public async Task LogoutAsync()
    {
        AccessToken = null;
        await sessionStorage.DeleteAsync(TokenKey);
        IsInitialized = true;
    }

    private sealed record LoginResponse(string AccessToken);
}