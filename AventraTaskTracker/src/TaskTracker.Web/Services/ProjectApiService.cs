using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TaskTracker.Web.Services;

public sealed record ProjectDto(int Id, string Name, string? Description);
public sealed record ProjectRequest(string Name, string? Description);

public sealed class ProjectApiService(
    IHttpClientFactory clients,
    AuthService auth)
{
    private readonly HttpClient _client = clients.CreateClient("TaskTrackerApi");

    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, "Project");
        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<ProjectDto>>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty project response.");
    }

    public async Task<ProjectDto> CreateAsync(
        ProjectRequest project,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Post, "Project");
        request.Content = JsonContent.Create(project);

        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<ProjectDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty created-project response.");
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string uri)
    {
        if (!auth.IsLoggedIn)
            throw new UnauthorizedAccessException("Please log in to manage projects.");

        var request = new HttpRequestMessage(method, uri);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        return request;
    }

    public async Task<ProjectDto> UpdateAsync(
    int id,
    ProjectRequest project,
    CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Put, $"Project/{id}");
        request.Content = JsonContent.Create(project);

        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<ProjectDto>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("The API returned an empty updated-project response.");
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Delete, $"Project/{id}");
        using var response = await _client.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        var details = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(details)
                ? $"Project API request failed ({(int)response.StatusCode})."
                : details,
            inner: null,
            statusCode: response.StatusCode);
    }
}