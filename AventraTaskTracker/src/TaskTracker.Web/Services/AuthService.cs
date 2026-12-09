using System.Net.Http.Json;

namespace TaskTracker.Web.Services
{
    public sealed class AuthService(IHttpClientFactory clients)
    {
        private readonly HttpClient _client = clients.CreateClient("TaskTrackerApi");

        public string? AccessToken { get; private set; }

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
            return null;
        }

        private sealed record LoginResponse(string AccessToken);

        public bool IsLoggedIn => !string.IsNullOrWhiteSpace(AccessToken);

        public void Logout()
        {
            AccessToken = null;
        }
    }
}